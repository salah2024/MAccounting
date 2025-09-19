using Accounting.Application.Interface.UserSection.RoleTask.Commands.DeleteRoleTaskDate;
using Accounting.Application.Interface.UserSection.RoleTask.Commands.InsertRoleTasks;
using Accounting.Application.Interface.UserSection.RoleTask.Queries.GetRolesForCombo;
using Accounting.Application.Interface.UserSection.RoleTask.Queries.GetRoleTaskForLoad;
using Accounting.Application.Interface.UserSection.RoleTask.Queries.GetTasksForCheckBox;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Users;

public interface IRoleTaskFacad
{
    IInsertRoleTaskService insertRoleTaskService { get; }
    IGetRolesForComboService getRolesForComboService { get; }
    IGetTasksForCheckBoxService getTasksForCheckBoxService { get; }
    IGetRoleTaskForLoadService getRoleTaskForLoadService { get; }
    IDeleteRoleTaskDateService deleteRoleTaskDateService { get; }
}