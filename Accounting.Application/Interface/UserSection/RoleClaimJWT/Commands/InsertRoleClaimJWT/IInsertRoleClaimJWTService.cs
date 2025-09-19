using Accounting.Application.Services.UserSection.RoleClaimJWT.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.RoleClaimJWT.Commands.InsertRoleClaimJWT;

public interface IInsertRoleClaimJWTService
{
    ResultDto InsertRoleClaimJWT(NewRoleClaimJWTFrm reqFrm);
}