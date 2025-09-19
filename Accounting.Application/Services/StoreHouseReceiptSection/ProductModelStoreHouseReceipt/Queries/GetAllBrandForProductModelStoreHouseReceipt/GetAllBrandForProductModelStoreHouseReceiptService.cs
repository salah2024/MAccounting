using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetAllBrandForProductModelStoreHouseReceipt;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetAllBrandForProductModelStoreHouseReceipt;

public class GetAllBrandForProductModelStoreHouseReceiptService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IGetAllBrandForProductModelStoreHouseReceiptService
{
    private IDataBaseContext _context = context;
    private readonly Guid languageId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetUserLanguageIdFromToken() : new Guid();

    public ResultDto<List<ResultBrandForProductModelStoreHouseReceiptDto>> GetAllBrandForProductModelStoreHouseReceipt()
    {
        var BrandInfo = _context.Brands
            .Select(x => new ResultBrandForProductModelStoreHouseReceiptDto()
            {
                Id = x.ID,
                Name = x.BrandTranslates.Where(x => x.LanguageId == languageId).FirstOrDefault() != null ?
                    x.BrandTranslates.Where(x => x.LanguageId == languageId).First().Name :
                    x.Name,
                Order = x.Order
            }).OrderBy(x => x.Order).ToList();

        return new ResultDto<List<ResultBrandForProductModelStoreHouseReceiptDto>>()
        {
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly, //"The list was returned correctly",
            Data = BrandInfo,
            ListCount = BrandInfo.Count()
        };
    }
}