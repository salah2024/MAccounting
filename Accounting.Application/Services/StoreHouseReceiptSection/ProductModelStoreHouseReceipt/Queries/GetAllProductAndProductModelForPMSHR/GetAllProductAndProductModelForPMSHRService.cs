using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetAllProductAndProductModelForPMSHR;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Common.Pagination;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetAllProductAndProductModelForPMSHR;

public class GetAllProductAndProductModelForPMSHRService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IGetAllProductAndProductModelForPMSHRService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid LanguageId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetUserLanguageIdFromToken() : new Guid();

    public ResultDto<List<ResultGetAllProductAndProductModelForPMSHRDto>> GetAllProductAndProductModelList(RequestGetAllProductAndProductModelForPMSHRDto Request)
    {
        int rowsCount = 0;
        if (Request.CategoryId != null)
        {
            bool blnHasChild = _context.Categories.Any(xx => xx.ParentId == Request.CategoryId);
            if (blnHasChild)
            {
                string strMessage1 = "the category selected not node";
                return new ResultDto<List<ResultGetAllProductAndProductModelForPMSHRDto>>()
                {
                    Data = null,
                    IsSuccess = false,
                    Message = strMessage1,
                };
            }
        }
        var qryProductAndProductModels = _context.ProductModels
             //.Include(x => x.Product).ThenInclude(x => x.ProductTranslates)
             //.Include(x => x.Product).ThenInclude(x => x.Brand).Include(x => x.Product).ThenInclude(x => x.Brand).ThenInclude(x => x.BrandTranslates)
             //.Include(x => x.ProductModelTranslates)
             //.Include(x => x.ProfitRateType)
             .Where(x => x.Product.IsActive == true)
             .Select(x => new ResultGetAllProductAndProductModelForPMSHRDto()
             {
                 ProductModelId = x.ID,
                 CategoryId = x.Product.CategoryId,
                 BrandId = x.Product.BrandId,
                 Code = x.Product.Code,
                 ProfitRate = x.ProfitRate,
                 ProfitRateTypeName = x.ProfitRateType != null ? x.ProfitRateType.Name : "%",
                 ProductName = x.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).First().Name :
                        x.Product.Name,
                 ProductModelName = x.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).First().Name :
                        x.Name.ToLower() == "withoutmodel" ? "" : x.Name,
                 BrandName = x.Product.Brand.BrandTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                         x.Product.Brand.BrandTranslates.Where(x => x.LanguageId == LanguageId).First().Name : x.Product.Brand.Name,
                 lstBarcode = x.ProductModelBarcodes.Select(b => b.Barcode).ToList(),
                 lstPS = x.ProductModelPropertySubProperties.Select(PM => new PSForProductAndProductModelDto
                 {
                     PropertyId = PM.PropertySubProperty.PropertyId,
                     SubPropertyId = PM.PropertySubProperty.SubPropertyId,
                     PropertyName = PM.PropertySubProperty.Property.Name,
                     SubPropertyName = PM.PropertySubProperty.SubProperty.Name,
                 }).ToList()
             }).AsEnumerable();


        if (Request.CategoryId != null)
        {
            qryProductAndProductModels = qryProductAndProductModels.Where(x => x.CategoryId == Request.CategoryId);
        }
        if (Request.BrandId != null)
        {
            qryProductAndProductModels = qryProductAndProductModels.Where(x => x.BrandId == Request.BrandId);
        }
        string strSearchValue = Request.parameterAndSearchValue.SearchValue.ToLower();
        if (strSearchValue != "")
        {
            if (qryProductAndProductModels != null)
            {
                qryProductAndProductModels = qryProductAndProductModels
                    .Where(x => x.ProductName.ToLower().Contains(strSearchValue)
                                || x.ProductModelName.ToLower().Contains(strSearchValue)
                                || x.lstBarcode.Any(barcode => barcode.Contains(strSearchValue)));
            }
        }


        List<ResultGetAllProductAndProductModelForPMSHRDto> lstAllProductAndProductModels = new List<ResultGetAllProductAndProductModelForPMSHRDto>();
        lstAllProductAndProductModels = qryProductAndProductModels.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
        string strMessage = ConstantKeys.ListMessageCorrectly; //"The list was returned correctly";
        return new ResultDto<List<ResultGetAllProductAndProductModelForPMSHRDto>>()
        {
            Data = lstAllProductAndProductModels,
            IsSuccess = true,
            Message = strMessage,
            ListCount = rowsCount
        };
    }
}