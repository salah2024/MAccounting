using Accounting.Application.Interface.Application.SellFactorSection.InvoiceDraft.Commands;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.SellFactor;
using Accounting.Domain.Entities.Store.BascketFavorite;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Commands.AddProductModelToInvoiceDraft;

public class AddProductModelToInvoiceDraftService(
    IDataBaseContext context,
    IDateTimeService dateTimeService,
    IHttpContextAccessor httpContextAccessor)
    : IAddProductModelToInvoiceDraftService
{
    private readonly IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IDateTimeService _dateTimeService = dateTimeService;

    public async Task<ResultDto<ResultAddProductModelToInvoiceDraftDto>> ExecuteAsync(RequestAddProductModelToInvoiceDraftDto request)
    {
        var result = new ResultDto<ResultAddProductModelToInvoiceDraftDto>
        {
            Data = new()
            {
                CountInCart = request.Count
            }
        };

        var productModel = await _context.ProductModels
            .Where(x => x.ID == request.ProductModelId)
            .FirstOrDefaultAsync(x => x.JpProductId != null);
        if (productModel is null)
        {
            result.Message = "محصول یافت نشد";
            return result;
        }

        // بررسی موجودی کالا در جهان پیوند
        await using (var connection = new SqlConnection(ConstantKeys.JpConnectionString))
        {
            string jpQuery = @$"
                                SELECT
                                    CAST([Income] - [Outcome] AS INT) AS [ProductStock]
                                FROM 
                                    [StoreServiceDef]
                                WHERE 
                                    [ID]  = ${productModel.JpProductId!};
                                ";

            await using (var command = new SqlCommand(jpQuery, connection))
            {
                connection.Open();
                await using (var reader = await command.ExecuteReaderAsync())
                {
                    while (reader.Read())
                    {
                        var productStock = reader.GetInt32(reader.GetOrdinal("ProductStock"));
                        if (productStock <= 0)
                        {
                            // ناموجود
                            productModel.StockQuantity = productStock;
                            result.Data.CountInCart = 0;
                            result.Data.ProductOutOfStockInJp = true;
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
                            result.Data.CountInCart = productStock;
                        }
                    }
                }
            }
        }

        var visitorId = _httpContextAccessor.HttpContext.GetLoggedInUserId();
        var now = _dateTimeService.GetDateTimeNow();

        if (request.CustomerPlaceInfoId != null)
        {
            // آیا این مغازه متعلق به ویزیتور داخل سیستم هست
            if (!await _context.CustomerPlaceInfo.AnyAsync(x => x.UserInfo.CreatorId == visitorId))
            {
                result.Message = "ویزیتور این مغازه شما نیستید";
                return result;
            }

            var customerPlaceInfoInvoiceDraftId = await _context.CustomerPlaceInvoiceDrafts
            .Where(x => !x.IsConfirm)
            .Where(x => x.CustomerPlaceId == request.CustomerPlaceInfoId)
            .Select(x => x.ID)
            .FirstOrDefaultAsync();
            // ایجاد پیش فاکتور
            if (customerPlaceInfoInvoiceDraftId == default(Guid))
            {
                if (result.Data.CountInCart > 0)
                {
                    var lastInvoiceDraftNumber = await _context.CustomerPlaceInvoiceDrafts.OrderByDescending(x => x.Number)
                        .Select(x => x.Number)
                        .FirstOrDefaultAsync();
                    lastInvoiceDraftNumber++;
                    _context.CustomerPlaceInvoiceDrafts.Add(new clsCustomerPlaceInvoiceDraft()
                    {
                        CreatorId = visitorId,
                        InsertDateTime = now,
                        CustomerPlaceId = request.CustomerPlaceInfoId.Value,
                        Number = lastInvoiceDraftNumber,
                        VisitorId = visitorId,
                        Products = new List<clsCustomerPlaceInvoiceDraftProduct>
                        {
                            new clsCustomerPlaceInvoiceDraftProduct()
                            {
                                CreatorId = visitorId,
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
                var customerPlaceInfoInvoiceDraftProductModel = await _context.CustomerPlaceInvoiceDraftProducts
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
                        _context.CustomerPlaceInvoiceDraftProducts.Remove(customerPlaceInfoInvoiceDraftProductModel);

                        // اگر تعداد محصولات داخل پیش فاکتور یک باشد
                        // یعنی محصولی داخل پیش فاکتور نیست
                        // چون در بالا یک مورد را حذف کرده ایم
                        // پس باید کل پیش فاکتور را حذف کنیم
                        if (await _context.CustomerPlaceInvoiceDrafts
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
                            _context.CustomerPlaceInvoiceDrafts.Attach(customerPlaceInvoiceDraftToRemove);
                            _context.CustomerPlaceInvoiceDrafts.Remove(customerPlaceInvoiceDraftToRemove);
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
                        _context.CustomerPlaceInvoiceDraftProducts.Add(new clsCustomerPlaceInvoiceDraftProduct
                        {
                            CreatorId = visitorId,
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
            var userInvoiceDraftId = await _context.InvoiceDrafts
            .Where(x => !x.IsConfirm)
            .Where(x => x.UserId == visitorId)
            .Select(x => x.ID)
            .FirstOrDefaultAsync();
            // ایجاد پیش فاکتور
            if (userInvoiceDraftId == default(Guid))
            {
                if (result.Data.CountInCart > 0)
                {
                    var lastInvoiceDraftNumber = await _context.InvoiceDrafts.OrderByDescending(x => x.Number)
                        .Select(x => x.Number)
                        .FirstOrDefaultAsync();
                    lastInvoiceDraftNumber++;
                    _context.InvoiceDrafts.Add(new clsInvoiceDraft()
                    {
                        CreatorId = visitorId,
                        InsertDateTime = now,
                        UserId = visitorId,
                        Number = lastInvoiceDraftNumber,
                        Products = new List<clsInvoiceDraftProduct>
                    {
                        new clsInvoiceDraftProduct()
                        {
                            CreatorId = visitorId,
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
                var invoiceDraftProductModel = await _context.InvoiceDraftProducts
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
                        _context.InvoiceDraftProducts.Remove(invoiceDraftProductModel);

                        // اگر تعداد محصولات داخل پیش فاکتور یک باشد
                        // یعنی محصولی داخل پیش فاکتور نیست
                        // چون در بالا یک مورد را حذف کرده ایم
                        // پس باید کل پیش فاکتور را حذف کنیم
                        if (await _context.InvoiceDrafts
                                .Where(x =>
                                    x.UserId == visitorId
                                    && x.ID == userInvoiceDraftId
                                )
                                .Select(x => x.Products.Count)
                                .FirstOrDefaultAsync() == 1)
                        {
                            var invoiceDraftToRemove = new clsInvoiceDraft
                            {
                                ID = userInvoiceDraftId
                            };
                            _context.InvoiceDrafts.Attach(invoiceDraftToRemove);
                            _context.InvoiceDrafts.Remove(invoiceDraftToRemove);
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
                        _context.InvoiceDraftProducts.Add(new clsInvoiceDraftProduct
                        {
                            CreatorId = visitorId,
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

        await _context.SaveChangesAsync();
        result.IsSuccess = true;
        return result;
    }
}