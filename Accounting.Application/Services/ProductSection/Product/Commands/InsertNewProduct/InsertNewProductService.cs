using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Product.Commands.InsertNewProduct;
using Accounting.Application.Services.ProductSection.Product.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Product;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.ProductSection.Product.Commands.InsertNewProduct;

public class InsertNewProductService : IInsertNewProductService
{
    private readonly IDataBaseContext _context;
    private readonly IDateTimeService _dateTimeService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public InsertNewProductService(
        IDataBaseContext context,
        IDateTimeService dateTimeService,
        IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _dateTimeService = dateTimeService;
        _httpContextAccessor = httpContextAccessor;
    }

    private string GetAdditionalCode()
    {
        var getLastAdditionalCode1 = _context.Products.Select(item => new ProductAddtionalCodDto
        {
            AdditionalCode = item.AdditionalCode,
            dAdditionalCode = decimal.Parse(item.AdditionalCode == "" ? "0000000" : item.AdditionalCode),
        }).ToList();

        string AdditionalCode;
        var getLastAdditionalCode = getLastAdditionalCode1.OrderByDescending(cc => cc.dAdditionalCode).FirstOrDefault();
        if (getLastAdditionalCode == null)
        {
            AdditionalCode = "0000001";
        }
        else
        {
            AdditionalCode = (getLastAdditionalCode.dAdditionalCode + 1).ToString("0000000");
        }
        return AdditionalCode;
    }

    public async Task<ResultDto<ResultInsertNewProductDto>> InsertNewProduct(NewProductFrm request)
    {
        var result = new ResultDto<ResultInsertNewProductDto>();
        string strCode = request.Code;

        // آیا کد وارد شده برای محصول تکراری است ؟
        while (await _context.Products.AnyAsync(x => x.Code == strCode))
        {
            decimal dCode = decimal.Parse(request.Code);
            strCode = (dCode + 1).ToString();

            //result.Message = "code is duplicated";
            //return result;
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

        // اگر برندی وارد شده بود
        if (request.BrandId != null)
        {
            // اگر برند وارد شده وجود نداشت
            if (!await _context.Brands.AnyAsync(x => x.ID == request.BrandId))
            {
                result.Message = "The selected brand was not found!";
                return result;
            }
        }

        // زمان الان
        var now = _dateTimeService.GetDateTimeNow();
        var userId = _httpContextAccessor.HttpContext.GetLoggedInUserId();

        Guid gproductId = Guid.NewGuid();
        clsProduct productToAdd = new clsProduct()
        {
            ID = gproductId,
            BrandId = request.BrandId,
            Name = request.Name,
            Code = request.Code,
            AdditionalCode = GetAdditionalCode(),
            CategoryId = request.CategoryId,
            NickName = request.NickName,
            Description = request.Description,
            IsActive = true,
            CreatorId = userId,
            InsertDateTime = now,
        };
        _context.Products.Add(productToAdd);
        clsProductModel productModel = new clsProductModel()
        {
            ProductId = gproductId,
            Name = "WithoutModel",
            MainBarcode = productToAdd.Code,
            Description = productToAdd.Description,
            AdditionalCode = productToAdd.AdditionalCode,
            KeyWord = "",
            CreatorId = userId,
            InsertDateTime = now,
        };

        #region Add product categories

        // گرفتن خود دسته بندی و تمامی پرنت های آن جهت درج در جدول دسته بندی های محصول
        // Products categories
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
            productToAdd.ProductCategories.Add(new clsProductCategory()
            {
                CategoryId = categoryId,
                InsertDateTime = now,
                CreatorId = userId
            });
        }

        #endregion

        _context.ProductModels.Add(productModel);
        await _context.SaveChangesAsync();
        result.Data = new ResultInsertNewProductDto()
        {
            ProductId = gproductId
        };
        result.Message = ConstantKeys.InsertDoneSuccessfully;
        result.IsSuccess = true;
        return result;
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