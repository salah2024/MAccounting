using Accounting.Application.Services.UserSection.User.Queries.GetUserMediaWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.User.Queries.GetUserMediaWithId;

public interface IGetUserMediaWithIdService
{
    ResultDto<ResultUserMediaWithIdDto> GetUserMediaWithId(RequestUserMediaWithIdDto Request);
}