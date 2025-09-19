using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Interface.UserSection.Role.Commands.DeleteRole;
using Accounting.Application.Interface.UserSection.Role.Commands.InsertRole;
using Accounting.Application.Interface.UserSection.Role.Commands.UpdateRole;
using Accounting.Application.Interface.UserSection.Role.Queries.GetAllRoles;
using Accounting.Application.Interface.UserSection.Role.Queries.GetAllRolesForCheckBox;
using Accounting.Application.Interface.UserSection.Role.Queries.GetRoleWithId;
using Accounting.Application.Interface.UserSection.Role.Queries.ViewRoleDetails;
using Accounting.Application.Services.UserSection.Role.Commands.DeleteRole;
using Accounting.Application.Services.UserSection.Role.Commands.InsertRole;
using Accounting.Application.Services.UserSection.Role.Commands.UpdateRole;
using Accounting.Application.Services.UserSection.Role.Queries.GetAllRoles;
using Accounting.Application.Services.UserSection.Role.Queries.GetAllRolesForCheckBox;
using Accounting.Application.Services.UserSection.Role.Queries.GetRoleWithId;
using Accounting.Application.Services.UserSection.Role.Queries.ViewRoleDetails;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Users;

public class RoleFacad(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IRoleFacad
{
    private readonly IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    private IGetAllRolesService _getAllRolesService;
    public IGetAllRolesService getAllRolesService
    {

        get
        {
            return _getAllRolesService = _getAllRolesService ?? new GetAllRolesService(_context, _httpContextAccessor);//, _appLogService);
        }
    }
    private IInsertNewRoleService _insertNewRoleService;
    public IInsertNewRoleService insertNewRoleService
    {
        get
        {
            return _insertNewRoleService = _insertNewRoleService ?? new InsertNewRoleService(_context);//, _appLogService);
        }
    }
    private IUpdateRoleService _updateRoleService;
    public IUpdateRoleService updateRoleService
    {
        get
        {
            return _updateRoleService = _updateRoleService ?? new UpdateRoleService(_context);//, _appLogService);
        }
    }

    private IDeleteRoleService _deleteRoleService;
    public IDeleteRoleService deleteRoleService
    {
        get
        {
            return _deleteRoleService = _deleteRoleService ?? new DeleteRoleService(_context);//, _appLogService);
        }
    }


    private IGetRoleWithIdService _getRoleWithIdService;
    public IGetRoleWithIdService getRoleWithIdService
    {
        get
        {
            return _getRoleWithIdService = _getRoleWithIdService ?? new GetRoleWithIdService(_context);//, _appLogService);
        }
    }

    private IViewRoleDetailsService _viewRoleDetailsService;
    public IViewRoleDetailsService viewRoleDetailsService
    {
        get
        {
            return _viewRoleDetailsService = _viewRoleDetailsService ?? new ViewRoleDetailsService(_context);//, _appLogService);
        }
    }

    private IGetAllRolesForCheckBoxService _getAllRolesForCheckBoxService;
    public IGetAllRolesForCheckBoxService getAllRolesForCheckBoxService
    {
        get
        {
            return _getAllRolesForCheckBoxService = _getAllRolesForCheckBoxService ?? new GetAllRolesForCheckBoxService(_context);//, _appLogService);
        }
    }
}