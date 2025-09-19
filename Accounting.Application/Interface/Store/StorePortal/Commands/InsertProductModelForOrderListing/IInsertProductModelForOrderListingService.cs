using Accounting.Common.Dto;
using static Accounting.Application.Services.Store.StorePortal.Commands.InsertProductModelForOrderListing.InsertProductModelForOrderListingService;

namespace Accounting.Application.Interface.Store.StorePortal.Commands.InsertProductModelForOrderListing;

public interface IInsertProductModelForOrderListingService
{
    ResultDto InsertUpdateProductModelForOrderListing(List<RequestProductModelForOrderListingDto> lstRequest);
}
