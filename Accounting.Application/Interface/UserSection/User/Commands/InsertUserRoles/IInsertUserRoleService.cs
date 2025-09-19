using Accounting.Application.Services.UserSection.User.Commands.InsertUserRole;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.User.Commands.InsertUserRoles;

public interface IInsertUserRoleService
{
    public ResultDto InsertUserRole(RequestUserRoleListForInsertDto Request);
}