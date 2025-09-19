using Accounting.Application.Services.UserSection.Role.Queries.GetRoleWithId;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.UserSection.Role.Queries.GetRoleWithId;

public interface IGetRoleWithIdService
{
    ResultDto<ResultRoleDto> GetRoleWithId(RequestRoleDto Request, ResultGetTokenDto resultGetTokenDto);
}