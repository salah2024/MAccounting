using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.IdentitySection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Product.Commands.UpdateProduct;
using Accounting.Application.Services.Common.GenerateCodeForProduct;
using Accounting.Application.Services.ProductSection.Product.Forms;
using Accounting.Application.Services.ProductSection.Product.Queries.GetGenerateCodeForProductInsert;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Product;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.ProductSection.Product.Commands.UpdateProduct;

public class UpdateProductService(IDataBaseContext context, IDateTimeService dateTimeService, IApplicationUserManager userManager) : IUpdateProductService
{
    private readonly IDataBaseContext _context = context;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly IApplicationUserManager _userManager = userManager;

    public async Task<ResultDto> ExecuteAsync(UpdateProductFrm request)
    {
        // خروجی نهایی
        var result = new ResultDto();
        var userId = _userManager.GetLoggedInUserId();

        // محصولی که قرار است ویرایش شود
        var productToUpdate = await _context.Products
            .Include(x => x.ProductsGuilds)
            .Include(x => x.ProductCategories)
            .SingleOrDefaultAsync(p => p.ID == request.ProductId);

        if (productToUpdate is null)
        {
            result.Message = ConstantKeys.RecordNotFound;
            return result;
        }


        string NewCode = request.Code;
        // اگر دسته بندی تغییر پیدا کرده بود
        if (productToUpdate.CategoryId != request.CategoryId)
        {
            //بایستی برای محصول کد جدید طبق دسته بندی جدید ایجاد گردد
            RequestGetGenerateCodeForProductInsertDto requestGenerateCode = new RequestGetGenerateCodeForProductInsertDto
            {
                CategoryId = request.CategoryId
            };
            ResultDto<ResultGetGenerateCodeForProductInsertDto> resultGetnerateCode =
                clsGenerateCodeForProductService.GetnerateCode(_context, requestGenerateCode);

            if (resultGetnerateCode.IsSuccess)
            {
                NewCode = resultGetnerateCode.Data != null ? resultGetnerateCode.Data.Code : "";
            }
            else
            {
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = " new code not Generate, " + resultGetnerateCode.Message
                };
            }
            // اگر دسته بندی وارد شده وجود نداشت
            if (!await _context.Categories.AnyAsync(x => x.ID == request.CategoryId))
            {
                result.Message = "Category id was not found!";
                return result;
            }

            // اگر دسته بندی وارد شده برگ نباشد
            // Is category not leaf node ?
            if (await _context.Categories.AnyAsync(x => x.ParentId == request.CategoryId))
            {
                result.Message = "the category selected not be node";
                return result;
            }

            // به روز رسانی جدول سابقه دسته بندی های محصول

            // غیر فعال کردن تمامی دسته بندی های این محصول
            foreach (var productCategory in productToUpdate.ProductCategories)
            {
                productCategory.RemoveDateTime = _now;
                productCategory.IsDeleted = true;
                productCategory.DeleterId = userId;
            }

            // افزودن این دسته بندی و والد های آن به جدول سابقه دسته بندی های محصول
            // گرفتن خود دسته بندی و تمامی پرنت های آن جهت درج در جدول دسته بندی های محصول
            // Product categories
            var id = request.CategoryId;
            var categoryWithAllOfItsParents = await _context.Categories
                .Where(member => member.ID == id
                                 || member.Children.Any(m => member.ID == m.ParentId))
                .ToListAsync(); //It's a MUST - get all children from the database

            var mainCategory = categoryWithAllOfItsParents.First(x => x.ID == request.CategoryId);
            var categoryIdsToAdd = new HashSet<Guid>();

            FindParents(mainCategory, categoryIdsToAdd);

            // چون دسته اصلی اضافه نمیشود پس دسته اصلی را هم در آخر سر اضافه میکنیم
            categoryIdsToAdd.Add(mainCategory.ID);
            foreach (var categoryId in categoryIdsToAdd)
            {
                _context.ProductCategories.Add(new clsProductCategory
                {
                    ProductId = productToUpdate.ID,
                    CategoryId = categoryId,
                    InsertDateTime = _now,
                    CreatorId = userId
                });
            }
        }


        // اگر کد محصول تغییر پیدا کرده بود
        if (NewCode != productToUpdate.Code)
        {
            // آیا کد وارد شده برای محصول تکراری است ؟
            if (await _context.Products.AnyAsync(x => x.Code == NewCode))
            {
                result.Message = "code is duplicated";
                return result;
            }
            else
            {
                ///کدمحصول براساس دسته جدید تولید میشود
                productToUpdate.Code = NewCode;

                //محصولات 
                int intCurrentProductModelCode = 1;
                var AllProductModel = await _context.ProductModels.OrderBy(x => x.MainBarcode).Where(x => x.ProductId == productToUpdate.ID).ToListAsync();
                foreach (var ProductModel in AllProductModel)
                {
                    string strProductModelCode = "";
                    if (AllProductModel.Count > 99)
                    {
                        strProductModelCode = NewCode + intCurrentProductModelCode.ToString("000");
                        ProductModel.MainBarcode = strProductModelCode;
                    }
                    else
                    {
                        strProductModelCode = NewCode + intCurrentProductModelCode.ToString("00");
                        ProductModel.MainBarcode = strProductModelCode;
                    }
                    intCurrentProductModelCode++;
                }
            }
        }
        else
        {
            int intCurrentProductModelCode = 1;
            var AllProductModel = await _context.ProductModels.OrderBy(x => x.MainBarcode).Where(x => x.ProductId == productToUpdate.ID).ToListAsync();
            foreach (var ProductModel in AllProductModel)
            {
                string strProductModelCode = "";
                if (AllProductModel.Count > 99)
                {
                    strProductModelCode = NewCode + intCurrentProductModelCode.ToString("000");
                    ProductModel.MainBarcode = strProductModelCode;
                }
                else
                {
                    strProductModelCode = NewCode + intCurrentProductModelCode.ToString("00");
                    ProductModel.MainBarcode = strProductModelCode;
                }
                intCurrentProductModelCode++;
            }
        }

        // آیا برندی برای این محصول در نظر گرفته شده است
        if (request.BrandId != null)
        {
            // آیا برندی که توسط ادمین وارد شده است با مقدار داخل پایگاه داده مغایرت دارد ؟
            if (productToUpdate.BrandId != request.BrandId)
            {
                if (!await _context.Brands.AnyAsync(x => x.ID == request.BrandId))
                {
                    result.Message = "Brand id was not found!";
                    return result;
                }
            }
        }

        //آیا صنفی وارد شده است
        if (request.lstGuildForProductGuild is { Count: > 0 })
        {
            // حذف رکورد های تکراری
            request.lstGuildForProductGuild = request.lstGuildForProductGuild.Distinct().ToList();
            // فرضا ادمین 5 صنف به سمت سرور ارسال کرده است
            // باید به همان تعداد یعنی 5 صنف هم داخل پایگاه داده وجود داشته باشد
            if (await _context.Guilds.CountAsync(x => request.lstGuildForProductGuild.Contains(x.ID)) !=
                request.lstGuildForProductGuild.Count)
            {
                result.Message = "Guild Id(s) was not found!";
                return result;
            }

            // غیر فعال کردن صنف های اضافی
            // داخل پایگاه داده صنف 1 و 2 و 3 وجود دارد
            // و صنف هایی که ادمین میفرستد 2 و 3 و 4 است
            // و چون صنف 1 توسط ادمین فرستاده نشده است پس باید صنف 1 را از جدول
            // سابقه صنف های محصول غیر فعال کنیم پس باید اختلاف این دو لیست را قبل از هر چیز محاسبه کنیم
            var productGuildIds = productToUpdate.ProductsGuilds.Select(x => x.GuildId).ToList();
            var productGuildIdsToRemove = productGuildIds.Except(request.lstGuildForProductGuild).ToList();
            var productGuildsToRemove = productToUpdate.ProductsGuilds.Where(x => productGuildIdsToRemove.Contains(x.GuildId)).ToList();
            foreach (var productGuild in productGuildsToRemove)
            {
                productGuild.RemoveDateTime = _now;
                productGuild.IsDeleted = true;
                productGuild.DeleterId = userId;
            }

            // افزودن صنف های جدید
            // داخل پایگاه داده صنف 1 و 2 و 3 وجود دارد
            // و صنف هایی که ادمین میفرستد 2 و 3 و 4 است
            // و چون صنف 4 جزء صنف های حال حاضر این محصول نیست پس باید صنف 4 را به جدول
            // سابقه صنف های محصول اضافه کنیم
            var productGuildIdsToAdd = request.lstGuildForProductGuild.Except(productGuildIds).ToList();
            foreach (var guildId in productGuildIdsToAdd)
            {
                _context.ProductGuilds.Add(new clsProductGuild
                {
                    ProductId = productToUpdate.ID,
                    InsertDateTime = _now,
                    CreatorId = userId,
                    GuildId = guildId
                });
            }
        }
        // اگر هیچ برندی ارسال نکند باید تمامی صنف های این محصول را حذف کنیم
        else
        {
            foreach (var productGuild in productToUpdate.ProductsGuilds)
            {
                productGuild.IsDeleted = true;
                productGuild.DeleterId = userId;
                productGuild.RemoveDateTime = _now;
            }
        }

        productToUpdate.Name = request.Name;
        productToUpdate.Description = request.Description;
        productToUpdate.BrandId = request.BrandId;
        productToUpdate.CategoryId = request.CategoryId;
        productToUpdate.NickName = request.NickName;
        productToUpdate.UpdateDateTime = _now;
        productToUpdate.UpdaterId = userId;

        await _context.SaveChangesAsync();

        return new ResultDto
        {
            IsSuccess = true,
            Message = ConstantKeys.UpdateDoneSuccessfully
        };
    }

    private static void FindParents(clsCategory? category, HashSet<Guid> result)
    {
        if (category == null || category.Category == null)
        {
            return;
        }

        var item = category.Category;
        result.Add(item.ID);

        if (item.Category != null)
        {
            FindParents(item, result);
        }
    }
}