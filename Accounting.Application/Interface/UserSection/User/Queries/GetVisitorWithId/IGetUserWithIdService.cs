using Accounting.Application.Services.UserSection.User.Queries.GetUserWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.User.Queries.GetUserWithId;

public interface IGetUserWithIdService
{
    ResultDto<ResultGetUserWithIdDto> GetUserWithId(RequestGetUserWithIdDto Request);
}