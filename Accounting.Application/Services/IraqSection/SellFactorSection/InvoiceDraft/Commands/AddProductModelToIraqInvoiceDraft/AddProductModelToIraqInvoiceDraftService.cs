using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.IraqSection.SellFactorSection.InvoiceDraft.Commands;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Commands.AddProductModelToInvoiceDraft;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.SellFactor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.IraqSection.SellFactorSection.InvoiceDraft.Commands.AddProductModelToIraqInvoiceDraft;

public class AddProductModelToIraqInvoiceDraftService(
    IDataBaseContext context,
    IDateTimeService dateTimeService,
    IHttpContextAccessor httpContextAccessor)
    : IAddProductModelToIraqInvoiceDraftService
{
    public async Task<ResultDto<ResultAddProductModelToIraqInvoiceDraftDto>> ExecuteAsync(RequestAddProductModelToIraqInvoiceDraftDto request)
    {
        var result = new ResultDto<ResultAddProductModelToIraqInvoiceDraftDto>
        {
            Data = new()
            {
                CountInCart = request.Count
            }
        };
        var currentUserId = httpContextAccessor.HttpContext.GetLoggedInUserId();
        if (!await IsCurrentUserHasCustomerPlaceInfo(currentUserId))
        {
            result.Data.CountInCart = 0;
            result.Message = "-1";
            result.IsSuccess = true;
            return result;
        }

        var productModel = await context.ProductModels
            .Include(x => x.ProductModelStocks)
            .FirstOrDefaultAsync(x => x.ID == request.ProductModelId);
        if (productModel is null)
        {
            result.Message = "محصول یافت نشد";
            return result;
        }

        var productStock = productModel.ProductModelStocks.Sum(x => x.StockCount);
        if (productStock <= 0)
        {
            result.Data.CountInCart = 0;
            result.Data.ProductOutOfStock = true;
        }
        // تعداد درخواستی برابر با کل موجودی محصول
        else if (result.Data.CountInCart == productStock)
        {
            // تعداد کل یک محصول 25
            // تعداد محصولی که مشتری میخواهد به پیش فاکتور اضافه کند 25
            // 25 = 25
            // تمام موجودی این محصول داخل پیش فاکتور کاربر است
            result.Data.CountEqualProductStock = true;
        }
        // تعداد درخواستی بیشتر از حد مجاز
        else if (result.Data.CountInCart > productStock)
        {
            // تعداد را به حداکثر تعداد موجودی محصول تغییر میدهیم
            result.Data.CountEqualProductStock = true;
            // نباید اجازه دهیم تعداد یک محصول داخل سبد خرید بیشتر از اینت باشد
            result.Data.CountInCart = (int)productStock;
        }

        var now = dateTimeService.GetDateTimeNow();

        if (request.CustomerPlaceInfoId != null)
        {
            // آیا این مغازه متعلق به ویزیتور داخل سیستم هست
            if (!await context.CustomerPlaceInfo.AnyAsync(x => x.UserInfo.CreatorId == currentUserId))
            {
                result.Message = "ویزیتور این مغازه شما نیستید";
                return result;
            }

            var customerPlaceInfoInvoiceDraftId = await context.CustomerPlaceInvoiceDrafts
            .Where(x => !x.IsConfirm)
            .Where(x => x.CustomerPlaceId == request.CustomerPlaceInfoId)
            .Select(x => x.ID)
            .FirstOrDefaultAsync();
            // ایجاد پیش فاکتور
            if (customerPlaceInfoInvoiceDraftId == default(Guid))
            {
                if (result.Data.CountInCart > 0)
                {
                    var lastInvoiceDraftNumber = await context.CustomerPlaceInvoiceDrafts.OrderByDescending(x => x.Number)
                        .Select(x => x.Number)
                        .FirstOrDefaultAsync();
                    lastInvoiceDraftNumber++;
                    context.CustomerPlaceInvoiceDrafts.Add(new clsCustomerPlaceInvoiceDraft()
                    {
                        CreatorId = currentUserId,
                        InsertDateTime = now,
                        CustomerPlaceId = request.CustomerPlaceInfoId.Value,
                        Number = lastInvoiceDraftNumber,
                        VisitorId = currentUserId,
                        Products = new List<clsCustomerPlaceInvoiceDraftProduct>
                        {
                            new clsCustomerPlaceInvoiceDraftProduct()
                            {
                                CreatorId = currentUserId,
                                InsertDateTime = now,
                                Count = result.Data.CountInCart,
                                ProductModelId = request.ProductModelId
                            }
                        }
                    });
                }
            }
            // پیش فاکتور از قبل ایجاد شده است
            else
            {
                var customerPlaceInfoInvoiceDraftProductModel = await context.CustomerPlaceInvoiceDraftProducts
                    .Where(x => x.ProductModelId == request.ProductModelId)
                    .FirstOrDefaultAsync(x => x.CustomerPlaceInvoiceDraftId == customerPlaceInfoInvoiceDraftId);
                // محصول از قبل داخل پیش فاکتور کاربر وجود دارد
                // فقط باید تعداد را به روز رسانی کنیم
                if (customerPlaceInfoInvoiceDraftProductModel != null)
                {
                    // اگر تعداد صفر بود این محصول را از پیش فاکتور حذف میکنیم
                    if (result.Data.CountInCart == 0)
                    {
                        // یک مورد از محصولات پیش فاکتور کم می شود
                        context.CustomerPlaceInvoiceDraftProducts.Remove(customerPlaceInfoInvoiceDraftProductModel);

                        // اگر تعداد محصولات داخل پیش فاکتور یک باشد
                        // یعنی محصولی داخل پیش فاکتور نیست
                        // چون در بالا یک مورد را حذف کرده ایم
                        // پس باید کل پیش فاکتور را حذف کنیم
                        if (await context.CustomerPlaceInvoiceDrafts
                                .Where(x =>
                                    x.ID == customerPlaceInfoInvoiceDraftId
                                )
                                .Select(x => x.Products.Count)
                                .FirstOrDefaultAsync() == 1)
                        {
                            var customerPlaceInvoiceDraftToRemove = new clsCustomerPlaceInvoiceDraft
                            {
                                ID = customerPlaceInfoInvoiceDraftId
                            };
                            context.CustomerPlaceInvoiceDrafts.Attach(customerPlaceInvoiceDraftToRemove);
                            context.CustomerPlaceInvoiceDrafts.Remove(customerPlaceInvoiceDraftToRemove);
                        }
                    }
                    else
                    {
                        customerPlaceInfoInvoiceDraftProductModel.Count = result.Data.CountInCart;
                    }
                }
                // محصول برای بار اول است که به پیش فاکتور اضافه میشود
                else
                {
                    if (result.Data.CountInCart > 0)
                    {
                        context.CustomerPlaceInvoiceDraftProducts.Add(new clsCustomerPlaceInvoiceDraftProduct
                        {
                            CreatorId = currentUserId,
                            InsertDateTime = now,
                            Count = result.Data.CountInCart,
                            ProductModelId = request.ProductModelId,
                            CustomerPlaceInvoiceDraftId = customerPlaceInfoInvoiceDraftId
                        });
                    }
                    else
                    {
                        // کاربر روی دکمه سطل آشغال (تعداد صفر) کلیک کرده است
                        // در حالیکه در یک تب دیگر قبلا این محصول را حذف کرده است
                        // نیاز به انجام کاری نیست
                    }
                }
            }
        }
        else
        {
            var userInvoiceDraftId = await context.InvoiceDrafts
            .Where(x => !x.IsConfirm)
            .Where(x => x.UserId == currentUserId)
            .Select(x => x.ID)
            .FirstOrDefaultAsync();
            // ایجاد پیش فاکتور
            if (userInvoiceDraftId == default(Guid))
            {
                if (result.Data.CountInCart > 0)
                {
                    var lastInvoiceDraftNumber = await context.InvoiceDrafts.OrderByDescending(x => x.Number)
                        .Select(x => x.Number)
                        .FirstOrDefaultAsync();
                    lastInvoiceDraftNumber++;
                    context.InvoiceDrafts.Add(new clsInvoiceDraft()
                    {
                        CreatorId = currentUserId,
                        InsertDateTime = now,
                        UserId = currentUserId,
                        Number = lastInvoiceDraftNumber,
                        Products = new List<clsInvoiceDraftProduct>
                    {
                        new clsInvoiceDraftProduct()
                        {
                            CreatorId = currentUserId,
                            InsertDateTime = now,
                            Count = result.Data.CountInCart,
                            ProductModelId = request.ProductModelId
                        }
                    }
                    });
                }
            }
            // پیش فاکتور از قبل ایجاد شده است
            else
            {
                var invoiceDraftProductModel = await context.InvoiceDraftProducts
                    .Where(x => x.ProductModelId == request.ProductModelId)
                    .FirstOrDefaultAsync(x => x.InvoiceDraftId == userInvoiceDraftId);
                // محصول از قبل داخل پیش فاکتور کاربر وجود دارد
                // فقط باید تعداد را به روز رسانی کنیم
                if (invoiceDraftProductModel != null)
                {
                    // اگر تعداد صفر بود این محصول را از پیش فاکتور حذف میکنیم
                    if (result.Data.CountInCart == 0)
                    {
                        // یک مورد از محصولات پیش فاکتور کم می شود
                        context.InvoiceDraftProducts.Remove(invoiceDraftProductModel);

                        // اگر تعداد محصولات داخل پیش فاکتور یک باشد
                        // یعنی محصولی داخل پیش فاکتور نیست
                        // چون در بالا یک مورد را حذف کرده ایم
                        // پس باید کل پیش فاکتور را حذف کنیم
                        if (await context.InvoiceDrafts
                                .Where(x =>
                                    x.UserId == currentUserId
                                    && x.ID == userInvoiceDraftId
                                )
                                .Select(x => x.Products.Count)
                                .FirstOrDefaultAsync() == 1)
                        {
                            var invoiceDraftToRemove = new clsInvoiceDraft
                            {
                                ID = userInvoiceDraftId
                            };
                            context.InvoiceDrafts.Attach(invoiceDraftToRemove);
                            context.InvoiceDrafts.Remove(invoiceDraftToRemove);
                        }
                    }
                    else
                    {
                        invoiceDraftProductModel.Count = result.Data.CountInCart;
                    }
                }
                // محصول برای بار اول است که به پیش فاکتور اضافه میشود
                else
                {
                    if (result.Data.CountInCart > 0)
                    {
                        context.InvoiceDraftProducts.Add(new clsInvoiceDraftProduct
                        {
                            CreatorId = currentUserId,
                            InsertDateTime = now,
                            Count = result.Data.CountInCart,
                            ProductModelId = request.ProductModelId,
                            InvoiceDraftId = userInvoiceDraftId
                        });
                    }
                    else
                    {
                        // کاربر روی دکمه سطل آشغال (تعداد صفر) کلیک کرده است
                        // در حالیکه در یک تب دیگر قبلا این محصول را حذف کرده است
                        // نیاز به انجام کاری نیست
                    }
                }
            }
        }

        await context.SaveChangesAsync();
        result.IsSuccess = true;
        return result;
    }

    Task<bool> IsCurrentUserHasCustomerPlaceInfo(Guid userId) => context.CustomerPlaceInfo.AnyAsync(x => x.UserInfoId == userId);
}