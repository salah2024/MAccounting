using Accounting.Application.Services.UserSection.RoleTask.Commands.DeleteRoleTaskDate;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.RoleTask.Commands.DeleteRoleTaskDate;

public interface IDeleteRoleTaskDateService
{
    public ResultDto DeleteRoleTaskDate(RequestDeleteRoleTaskDateDto request);
}