using Accounting.Application.Interface.Store.StorePortal.Commands.InsertProductModelForOrderListing;
using Accounting.Application.Interface.Store.StorePortal.Queries.GetAllProductModelForOrderListing;
using Accounting.Application.Interface.Store.StorePortal.Queries.GetBrandForOrderListing;
using Accounting.Application.Interface.Store.StorePortal.Queries.GetCategoryForOrderListing;
using Accounting.Application.Interface.Store.StorePortal.Queries.StorePortalGetBrandMediaWithId;
using Accounting.Application.Interface.Store.StorePortal.Queries.StorePortalGetProductModelMediaWithId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Store.StorePortal;
public interface IStorePortalFacad
{
    IGetAllProductModelForOrderListingService getAllProductModelForOrderListingService { get; }
    IGetBrandForOrderListingService getBrandForOrderListingService { get; }
    IGetCategoryForOrderListingService getCategoryForOrderListingService { get; }
    IInsertProductModelForOrderListingService insertProductModelForOrderListingService { get; }
    IStorePortalGetProductModelMediaWithIdService storePortalGetProductModelMediaWithIdService { get; }
    IStorePortalGetBrandMediaWithIdService storePortalGetBrandMediaWithIdService { get; }
}
