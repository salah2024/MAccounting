using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Interface.UserSection.RoleTask.Commands.DeleteRoleTaskDate;
using Accounting.Application.Interface.UserSection.RoleTask.Commands.InsertRoleTasks;
using Accounting.Application.Interface.UserSection.RoleTask.Queries.GetRolesForCombo;
using Accounting.Application.Interface.UserSection.RoleTask.Queries.GetRoleTaskForLoad;
using Accounting.Application.Interface.UserSection.RoleTask.Queries.GetTasksForCheckBox;
using Accounting.Application.Services.UserSection.RoleTask.Commands.DeleteRoleTaskDate;
using Accounting.Application.Services.UserSection.RoleTask.Commands.InsertRoleTasks;
using Accounting.Application.Services.UserSection.RoleTask.Queries.GetRolesForCombo;
using Accounting.Application.Services.UserSection.RoleTask.Queries.GetRoleTaskForLoad;
using Accounting.Application.Services.UserSection.RoleTask.Queries.GetTasksForCheckBox;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Users;

public class RoleTaskFacad : IRoleTaskFacad
{
    private readonly IDataBaseContext _context;
    public RoleTaskFacad(IDataBaseContext context)
    {
        _context = context;
    }

    IInsertRoleTaskService _insertRoleTaskService;
    public IInsertRoleTaskService insertRoleTaskService
    {
        get
        {
            return _insertRoleTaskService = _insertRoleTaskService ?? new InsertRoleTaskService(_context);
        }
    }

    IGetRolesForComboService _getRolesForComboService;
    public IGetRolesForComboService getRolesForComboService
    {
        get
        {
            return _getRolesForComboService = _getRolesForComboService ?? new GetRolesForComboService(_context);
        }
    }
    IGetTasksForCheckBoxService _getTasksForCheckBoxService;
    public IGetTasksForCheckBoxService getTasksForCheckBoxService
    {
        get
        {
            return _getTasksForCheckBoxService = _getTasksForCheckBoxService ?? new GetTasksForCheckBoxService(_context);
        }
    }

    IGetRoleTaskForLoadService _getRoleTaskForLoadService;
    public IGetRoleTaskForLoadService getRoleTaskForLoadService
    {
        get
        {
            return _getRoleTaskForLoadService = _getRoleTaskForLoadService ?? new GetRoleTaskForLoadService(_context);
        }
    }

    IDeleteRoleTaskDateService _deleteRoleTaskDateService;
    public IDeleteRoleTaskDateService deleteRoleTaskDateService
    {
        get
        {
            return _deleteRoleTaskDateService = _deleteRoleTaskDateService ?? new DeleteRoleTaskDateService(_context);
        }
    }
}