using Accounting.Application.Services.UserSection.RoleClaimJWT.Queries.GetRoleClaimJWTWithRoleId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.RoleClaimJWT.Queries.GetRoleClaimJWTWithRoleId;

public interface IGetRoleClaimJWTWithRoleIdService
{
    ResultDto<List<ResultGetRoleClaimJWTWithRoleIdDto>> GetRoleClaimJWTWithRoleId(
        RequestGetRoleClaimJWTWithRoleIdDto reqFrm);
}