using Accounting.Application.Services.UserSection.Role.Commands.InsertRole;
using Accounting.Application.Services.UserSection.Role.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Role.Commands.InsertRole;

public interface IInsertNewRoleService
{
    ResultDto<ResultAddNewRoleDto> InsertNewRole(NewRoleFrm request);
}