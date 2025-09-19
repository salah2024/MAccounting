using Accounting.Application.Services.Store.ProductModel.Queries.GetAllProductModel;
using Accounting.Application.Services.Store.StorePortal.Queries.GetAllProductModelForOrderListing;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.StorePortal.Queries.GetAllProductModelForOrderListing;

public interface IGetAllProductModelForOrderListingService
{
    ResultDto<List<ProductModelForStoreDto>> GetAllProductModelForOrderListing(RequestGetAllProductModelForOrderListingDto Request);
}
