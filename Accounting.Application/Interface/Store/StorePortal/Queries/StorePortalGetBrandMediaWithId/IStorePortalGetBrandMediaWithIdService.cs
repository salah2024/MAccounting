using Accounting.Application.Services.Store.StorePortal.Queries.StorePortalGetBrandMediaWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.StorePortal.Queries.StorePortalGetBrandMediaWithId;

public interface IStorePortalGetBrandMediaWithIdService
{
    ResultDto<ResultStorePortalBrandMediaWithIdDto> StorePortalGetBrandMediaWithId(RequestStorePortalBrandMediaWithIdDto Request);
}