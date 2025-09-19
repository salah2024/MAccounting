using Accounting.Application.Interface.UserSection.RoleClaimJWT.Queries.GetRoleClaimJWTWithRoleId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.UserSection.RoleClaimJWT.Queries.GetRoleClaimJWTWithRoleId;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.UserSection.RoleClaimJWT.Queries.GetRoleClaimJWTWithId;

public class GetRoleClaimJWTWithRoleIdService: IGetRoleClaimJWTWithRoleIdService
{
    private IDataBaseContext _context;

    public GetRoleClaimJWTWithRoleIdService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetRoleClaimJWTWithRoleIdDto>> GetRoleClaimJWTWithRoleId(RequestGetRoleClaimJWTWithRoleIdDto reqFrm)
    {
        List<ResultGetRoleClaimJWTWithRoleIdDto> getClaim = _context.RoleClaimJwts
            .Where(r => r.RoleId == reqFrm.RoleId).Select(item => new ResultGetRoleClaimJWTWithRoleIdDto()
            {
                ClaimValue = item.ClaimValue
            }).ToList();

        return new ResultDto<List<ResultGetRoleClaimJWTWithRoleIdDto>>()
        {
            IsSuccess = true,
            Message = "list is",
            Data = getClaim
        };
    }
}