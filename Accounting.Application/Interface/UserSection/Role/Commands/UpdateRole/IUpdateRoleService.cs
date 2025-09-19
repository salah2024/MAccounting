using Accounting.Application.Services.UserSection.Role.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Role.Commands.UpdateRole;

public interface IUpdateRoleService
{
    ResultDto UpdateRole(UpdateRoleFrm Request);
}