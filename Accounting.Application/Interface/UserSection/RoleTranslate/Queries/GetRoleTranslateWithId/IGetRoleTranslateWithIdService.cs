using Accounting.Common.Dto;
using Accounting.Application.Services.UserSection.RoleTranslate.Queries.GetRoleTranslateWithId;

namespace Accounting.Application.Interface.UserSection.RoleTranslate.Queries.GetRoleTranslateWithId;

public interface IGetRoleTranslateWithIdService
{
    ResultDto<ResultGetRoleTranslateWithIdDto> GetRoleTranslateWithId(RequestGetRoleTranslateWithIdDto reqFrm);
}