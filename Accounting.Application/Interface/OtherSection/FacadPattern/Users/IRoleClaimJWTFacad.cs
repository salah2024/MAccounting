using Accounting.Application.Interface.UserSection.RoleClaimJWT.Commands.InsertRoleClaimJWT;
using Accounting.Application.Interface.UserSection.RoleClaimJWT.Queries.GetRoleClaimJWTWithRoleId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Users;

public interface IRoleClaimJWTFacad
{
    IInsertRoleClaimJWTService insertRoleClaimJWTService { get; }
    IGetRoleClaimJWTWithRoleIdService getRoleClaimJWTWithRoleIdService { get;}
}