using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.UserGroupTranslate.Commands.DeleteUserGroupTranslate;
using Accounting.Application.Interface.UserSection.UserGroupTranslate.Commands.InsertUserGroupTranslate;
using Accounting.Application.Interface.UserSection.UserGroupTranslate.Commands.UpdateUserGroupTranslate;
using Accounting.Application.Interface.UserSection.UserGroupTranslate.Queries.GetAllLanguageFotUserGroupTranslate;
using Accounting.Application.Interface.UserSection.UserGroupTranslate.Queries.GetAllUserGroupTranslate;
using Accounting.Application.Interface.UserSection.UserGroupTranslate.Queries.GetUserGroupTranslateWithId;
using Accounting.Application.Services.UserSection.UserGroupTranslate.Commands.DeleteUserGroupTranslate;
using Accounting.Application.Services.UserSection.UserGroupTranslate.Commands.InsertUserGroupTranslate;
using Accounting.Application.Services.UserSection.UserGroupTranslate.Commands.UpdateUserGroupTranslate;
using Accounting.Application.Services.UserSection.UserGroupTranslate.Queries.GetAllLanguageFotUserGroupTranslate;
using Accounting.Application.Services.UserSection.UserGroupTranslate.Queries.GetAllUserGroupTranslate;
using Accounting.Application.Services.UserSection.UserGroupTranslate.Queries.GetUserGroupTranslateWithId;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Users;

public class UserGroupTranslateFacad: IUserGroupTranslateFacad
{
    private IDataBaseContext _context;

    public UserGroupTranslateFacad(IDataBaseContext context)
    {
        _context = context;
    }

    private IInsertUserGroupTranslateService _insertUserGroupTranslateService;

    public IInsertUserGroupTranslateService insertUserGroupTranslateService
    {
        get
        {
            return _insertUserGroupTranslateService =
                _insertUserGroupTranslateService ?? new InsertUserGroupTranslateService(_context);
        }
    }

    private IUpdateUserGroupTranslateService _updateUserGroupTranslateService;

    public IUpdateUserGroupTranslateService updateUserGroupTranslateService
    {
        get
        {
            return _updateUserGroupTranslateService =
                _updateUserGroupTranslateService ?? new UpdateUserGroupTranslateService(_context);
        }
    }

    private IDeleteUserGroupTranslateService _deleteUserGroupTranslateService;

    public IDeleteUserGroupTranslateService deleteUserGroupTranslateService
    {
        get
        {
            return _deleteUserGroupTranslateService =
                _deleteUserGroupTranslateService ?? new DeleteUserGroupTranslateService(_context);
        }
    }

    private IGetAllLanguageFotUserGroupTranslateService _getAllLanguageFotUserGroupTranslateService;

    public IGetAllLanguageFotUserGroupTranslateService getAllLanguageFotUserGroupTranslateService
    {
        get
        {
            return _getAllLanguageFotUserGroupTranslateService = _getAllLanguageFotUserGroupTranslateService ??
                                                                 new GetAllLanguageFotUserGroupTranslateService(
                                                                     _context);
        }
    }

    private IGetAllUserGroupTranslateService _getAllUserGroupTranslateService;

    public IGetAllUserGroupTranslateService getAllUserGroupTranslateService
    {
        get
        {
            return _getAllUserGroupTranslateService =
                _getAllUserGroupTranslateService ?? new GetAllUserGroupTranslateService(_context);
        }
    }

    private IGetUserGroupTranslateWithIdService _getUserGroupTranslateWithIdService;

    public IGetUserGroupTranslateWithIdService getUserGroupTranslateWithIdService
    {
        get
        {
            return _getUserGroupTranslateWithIdService = _getUserGroupTranslateWithIdService ??
                                                         new GetUserGroupTranslateWithIdService(_context);
        }
    }
}