using Accounting.Application.Services.Store.StorePortal.Queries.GetBrandForOrderListing;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.StorePortal.Queries.GetBrandForOrderListing;

public interface IGetBrandForOrderListingService
{
    ResultDto<List<ResultBrandsForOrderListingDto>> GetBrandForOrderListing();
}
