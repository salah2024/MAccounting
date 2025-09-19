using Accounting.Application.Services.Store.StorePortal.Queries.GetBascketCountWithUserId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.StorePortal.Queries.GetBascketCountWithUserId;

public interface IGetBascketCountWithUserIdService
{
    ResultDto<ResultStorePortalBascketCountWithUserDto> GetBascketCountWithUserId();
}