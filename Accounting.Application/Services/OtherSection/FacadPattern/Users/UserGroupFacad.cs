using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAllAccountingHead;
using Accounting.Application.Interface.UserSection.UserGroup.Commands.DeleteUserGroup;
using Accounting.Application.Interface.UserSection.UserGroup.Commands.InsertUserGroup;
using Accounting.Application.Interface.UserSection.UserGroup.Commands.UpdateUserGroup;
using Accounting.Application.Interface.UserSection.UserGroup.Queries.GetAllUserGroupForCheckBox;
using Accounting.Application.Interface.UserSection.UserGroup.Queries.GetAllUserGroupForCombo;
using Accounting.Application.Interface.UserSection.UserGroup.Queries.GetDetailUserGroupForEdit;
using Accounting.Application.Interface.UserSection.UserGroup.Queries.GetUserGroupForDetails;
using Accounting.Application.Services.UserSection.UserGroup.Commands.DeleteUserGroup;
using Accounting.Application.Services.UserSection.UserGroup.Commands.InsertUserGroup;
using Accounting.Application.Services.UserSection.UserGroup.Commands.UpdateUserGroup;
using Accounting.Application.Services.UserSection.UserGroup.Queries.GetAllUserGroup;
using Accounting.Application.Services.UserSection.UserGroup.Queries.GetAllUserGroupForCheckBox;
using Accounting.Application.Services.UserSection.UserGroup.Queries.GetAllUserGroupForCombo;
using Accounting.Application.Services.UserSection.UserGroup.Queries.GetDetailUserGroupForEdit;
using Accounting.Application.Services.UserSection.UserGroup.Queries.GetUserGroupForDetails;
using DbLogger.Core.Application;
using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Interface.UserSection.UserGroup.Commands.UpdateUserGroupParent;
using Accounting.Application.Services.UserSection.UserGroup.Commands.UpdateUserGroupParent;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Users;

public class UserGroupFacad : IUserGroupFacad
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public UserGroupFacad(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    private IGetAllUserGroupForComboService _getAllUserGroupForComboService;

    public IGetAllUserGroupForComboService getAllUserGroupForComboService
    {
        get { return _getAllUserGroupForComboService ?? new GetAllUserGroupForComboService(_context, _appLogService); }
    }

    private IInsertUserGroupService _insertUserGroupService;

    public IInsertUserGroupService insertUserGroupService
    {
        get { return _insertUserGroupService ?? new InsertUserGroupService(_context, _appLogService); }
    }

    private IUpdateUserGroupService _updateUserGroupService;

    public IUpdateUserGroupService updateUserGroupService
    {
        get { return _updateUserGroupService ?? new UpdateUserGroupService(_context, _appLogService); }
    }

    private IDeleteUserGroupService _deleteUserGroupService;
    public IDeleteUserGroupService deleteUserGroupService
    {
        get
        {
            return _deleteUserGroupService ?? new DeleteUserGroupService(_context, _appLogService);
        }
    }

    private IGetDetailUserGroupForEditService _getDetailUserGroupForEditService;
    public IGetDetailUserGroupForEditService getDetailUserGroupForEditService
    {
        get
        {
            return _getDetailUserGroupForEditService ?? new GetDetailUserGroupForEditService(_context, _appLogService);
        }
    }

    private IGetAllUserGroupService _getAllUserGroupService;
    public IGetAllUserGroupService getAllUserGroupService
    {
        get
        {
            return _getAllUserGroupService ?? new GetAllUserGroupService(_context, _appLogService);
        }
    }

    private IGetUserGroupForDetailsService _getUserGroupForDetailsService;
    public IGetUserGroupForDetailsService getUserGroupForDetailsService
    {
        get
        {
            return _getUserGroupForDetailsService ?? new GetUserGroupForDetailsService(_context, _appLogService);
        }
    }

    private IGetAllUserGroupForCheckBoxService _getAllUserGroupForCheckBoxService;
    public IGetAllUserGroupForCheckBoxService getAllUserGroupForCheckBoxService
    {
        get
        {
            return _getAllUserGroupForCheckBoxService ?? new GetAllUserGroupForCheckBoxService(_context, _appLogService);
        }
    }
    private IUpdateUserGroupParentService _updateUserGroupParentService;
    public IUpdateUserGroupParentService updateUserGroupParentService
    {
        get
        {
            return _updateUserGroupParentService ?? new UpdateUserGroupParentService(_context, _appLogService);
        }
    }
}