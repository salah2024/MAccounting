using Accounting.Application.Services.Store.User.Queries.GetUserAddressWithUserId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.User.Queries.GetUserAddressWithUserId;

public interface IGetUserAddressWithUserIdService
{
    ResultDto<ResultGetUserAddressWithUserIdDto> GetUserAddressWithUserId(RequestGetUserAddressWithUserIdDto Request);
}