using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.StorePortal.Queries.GetBrandForOrderListing;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.Store.StorePortal.Queries.GetBrandForOrderListing;

public class GetBrandForOrderListingService: IGetBrandForOrderListingService
{
    private IDataBaseContext _context;
    public GetBrandForOrderListingService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultBrandsForOrderListingDto>> GetBrandForOrderListing()
    {
        var BrandInfo = _context.Brands.Select(x => new ResultBrandsForOrderListingDto()
        {
            Id = x.ID,
            Name = x.Name,
            //x.BrandTranslates.Where(x => x.LanguageId == languageId).FirstOrDefault() != null ?
            //    x.BrandTranslates.Where(x => x.LanguageId == languageId).FirstOrDefault().Name :
            Order = x.Order
        }).OrderBy(x => x.Order).ToList();

        return new ResultDto<List<ResultBrandsForOrderListingDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = BrandInfo,
            ListCount = BrandInfo.Count()
        };
    }
}
