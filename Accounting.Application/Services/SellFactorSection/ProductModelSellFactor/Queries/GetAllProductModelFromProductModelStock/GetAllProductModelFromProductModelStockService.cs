using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Queries.GetAllProductModelFromProductModelStock;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Common.Pagination;
using Accounting.Domain.Entities.SellFactor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllProductModelFromProductModelStock;

public class GetAllProductModelFromProductModelStockService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IGetAllProductModelFromProductModelStockService
{
    private IDataBaseContext _context = context;
    private readonly Guid LanguageId = httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();

    private List<Guid?> GetCategories(Guid? CategoryId, List<Guid?> lstgCategory)
    {
        var Category = _context.Categories.Where(x => x.ParentId == CategoryId).ToList();
        if (Category.Count != 0)
        {
            foreach (var item in Category)
            {
                GetCategories(item.ID, lstgCategory);
            }
        }
        else
        {
            lstgCategory.Add(CategoryId);
        }
        return lstgCategory;
    }

    private List<GetAllProductModelPropertySubPropertyStringForSFDto>
        GetPropertySubPropertyNames(List<GetAllProductModelPropertySubPropertyIdsForSFDto> lstPSIds)
    {
        List<GetAllProductModelPropertySubPropertyForSFDto> lstPMPS =
            new List<GetAllProductModelPropertySubPropertyForSFDto>();
        foreach (var item in lstPSIds)
        {
            GetAllProductModelPropertySubPropertyForSFDto PS
                = new GetAllProductModelPropertySubPropertyForSFDto();

            if (!lstPMPS.Any(x => x.PropertyId == item.PropertyId))
            {
                List<string> str = new List<string>();
                str.Add(item.SubPropertyName);
                PS.PropertyId = item.PropertyId;
                PS.PropertyName = item.PropertyName;
                PS.lstSubPropertyName = str;
                lstPMPS.Add(PS);
            }
            else
            {
                PS = lstPMPS.Where(x => x.PropertyId == item.PropertyId).FirstOrDefault();
                PS.lstSubPropertyName.Add(item.SubPropertyName);
            }
        }

        List<GetAllProductModelPropertySubPropertyStringForSFDto> lstPMPSString =
            new List<GetAllProductModelPropertySubPropertyStringForSFDto>();
        foreach (var P in lstPMPS)
        {
            string SubPropertys = "";
            for (int i = 0; i <= P.lstSubPropertyName.Count - 1; i++)
            {
                if ((i + 1) != P.lstSubPropertyName.Count)
                {
                    SubPropertys += P.lstSubPropertyName[i] + " , ";
                }
                else
                    SubPropertys += P.lstSubPropertyName[i];
            }
            GetAllProductModelPropertySubPropertyStringForSFDto PSString =
                new GetAllProductModelPropertySubPropertyStringForSFDto();
            PSString.PropertyName = P.PropertyName;
            PSString.SubPropertyNames = SubPropertys;
            lstPMPSString.Add(PSString);
        }
        return lstPMPSString;
    }

    public ResultDto<List<ProductModelForProductModelStockDto>>
        GetAllProductModelFromProductModelStock(RequestGetAllProductModelFromProductModelStockDto Request)
    {
        //Guid.Parse(resultGetTokenDto.LanguageId);
        var AllProductModel = _context.ProductModelStocks.OrderByDescending(x => x.InsertDateTime)
            .Select(x => new ProductModelForProductModelStockDto
            {
                ProductModelStockId = x.ID,
                CategoryId = x.ProductModel.Product.CategoryId,
                BrandId = x.ProductModel.Product.BrandId,
                AdditionalCode = x.ProductModel.AdditionalCode,
                ProductModelShowName = x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).First().Name :
                    x.ProductModel.Product.Name + " - " +
                    (x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).First().Name :
                        x.ProductModel.Name.ToLower() != "withoutmodel" ? " " + x.ProductModel.Name : ""),
                BrandFileName = x.ProductModel.Product.Brand.BrandMedias.OrderBy(x => x.Order).First().Media.FileName,
                BrandFilePath = x.ProductModel.Product.Brand.BrandMedias.OrderBy(x => x.Order).First().Media.FilePath,
                BrandName = x.ProductModel.Product.Brand.BrandTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.ProductModel.Product.Brand.BrandTranslates.Where(x => x.LanguageId == LanguageId).First().Name :
                    x.ProductModel.Product.Brand.Name,
                FileName = x.ProductModel.ProductModelMedias.OrderBy(x => x.Order).First().Media.FileName,
                FilePath = x.ProductModel.ProductModelMedias.OrderBy(x => x.Order).First().Media.FilePath,
                ProductName = x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).First().Name :
                    x.ProductModel.Product.Name,
                ProductModelName = x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).First().Name :
                    x.ProductModel.Name,
                ProductDescription = x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).First().Description :
                    x.ProductModel.Product.Description,
                ProductModelDescription = x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).First().Description :
                    x.ProductModel.Description,
                ProductModelId = x.ProductModelId,
                ProductDate = x.ProductDate,
                ExpireDate = x.ExpireDate,
                StorehouseName = x.Storehouse.Name,
                StorehouseId = x.StorehouseId,
                StockCount = x.StockCount,
                dStoreSellPrice = x.MainSellPrice,
                dStoreSellPriceInBaseCurrency = x.MainSellPriceInBaseCurrency,
                lstBarcode = x.ProductModel.ProductModelBarcodes.Select(b => b.Barcode).ToList(),
                lstPropertySubPropertyOnlyIds = x.ProductModelStockPropertySubProperties.Select(x => x.PropertySubPropertyId).ToList(),
                lstPropertySubPropertyIds =
                    x.ProductModelStockPropertySubProperties.Select(xx => new GetAllProductModelPropertySubPropertyIdsForSFDto
                    {
                        PropertyId = xx.PropertySubProperty.PropertyId,
                        PropertyName = xx.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                            xx.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).First().Name :
                            xx.PropertySubProperty.Property.Name,
                        SubPropertyName = xx.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                            xx.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).First().Name :
                            xx.PropertySubProperty.SubProperty.Name,
                        InsertDateTime = xx.PropertySubProperty.InsertDateTime
                    }).OrderBy(x => x.InsertDateTime).ToList(),
            }).Where(x => x.StockCount > 0).OrderBy(x => x.AdditionalCode).AsQueryable();
        if (Request.CategoryId != null)
        {
            List<Guid?> lstCategoryIds = new List<Guid?>();
            lstCategoryIds = GetCategories(Request.CategoryId, lstCategoryIds);
            AllProductModel = AllProductModel.Where(x => lstCategoryIds.Contains(x.CategoryId));
        }
        if (Request.BrandId != null)
        {
            AllProductModel = AllProductModel.Where(x => x.BrandId == Request.BrandId);
        }
        if (Request.Filter != null)
        {
            string strFilter = Request.Filter.ToLower();
            if (strFilter.Trim() != "")
            {
                AllProductModel = AllProductModel.Where(x =>
                    x.ProductModelName.ToLower().Contains(strFilter)
                    || x.ProductModelDescription.ToLower().Contains(strFilter)
                    || x.ProductName.ToLower().Contains(strFilter)
                    || x.ProductDescription.ToLower().Contains(strFilter)
                    || x.lstBarcode.Any(barcode => barcode.Contains(strFilter)));
            }
        }
        int rowsCount = 0;
        List<ProductModelForProductModelStockDto> lstPMS = AllProductModel.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
        List<Guid> lstPMSSF = lstPMS.Select(x => x.ProductModelStockId).ToList();
        //List<clsProductModelStockHistory> lstProductModelStockHistory = _context.ProductModelStockHistories.Where(x => lstPMSSF.Contains(x.ProductModelStockId)).ToList();
        if (lstPMS != null)
        {
            List<clsProductModelStockSellFactor> lstProductModelStockSellFactor = _context.ProductModelStockSellFactors
                .Where(x => x.Confirm != true && lstPMSSF.Contains(x.ProductModelStockId)).ToList();

            //List<Guid> lstProductModelId = new List<Guid>();
            //foreach (var item in lstPMS)
            //{
            //    lstProductModelId.Add(item.ProductModelId);
            //}

            foreach (var item in lstPMS)
            {
                ////بررسی فاکتورهای باز
                long OpenFactorCount = lstProductModelStockSellFactor.Where(x => x.ProductModelStockId == item.ProductModelStockId).Sum(x => x.Count);
                item.StockCountInOpenFactor = OpenFactorCount;

                item.lstPropertySubPropertyNames = item.lstPropertySubPropertyIds.Count != 0
                    ? GetPropertySubPropertyNames(item.lstPropertySubPropertyIds)
                    : new List<GetAllProductModelPropertySubPropertyStringForSFDto>();
            }
        }

        string strMessage = ConstantKeys.ListMessageCorrectly; //"the list was return correctly";
        return new ResultDto<List<ProductModelForProductModelStockDto>>()
        {
            Data = lstPMS,
            IsSuccess = true,
            Message = strMessage,
            ListCount = rowsCount
        };
    }
}