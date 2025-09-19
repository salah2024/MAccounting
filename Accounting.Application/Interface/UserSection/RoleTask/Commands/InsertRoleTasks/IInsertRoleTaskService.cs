using Accounting.Application.Services.UserSection.RoleTask.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.RoleTask.Commands.InsertRoleTasks;

public interface IInsertRoleTaskService
{
    ResultDto InserRoleTask(NewRoleTaskFrm request);
}