using Accounting.Application.Services.UserSection.Role.Commands.DeleteRole;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Role.Commands.DeleteRole;

public interface IDeleteRoleService
{
    ResultDto DeleteRole(RequestDeleteRoleDto Request);
}