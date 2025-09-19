using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.RoleTranslate.Commands.DeleteRoleTranslate;
using Accounting.Application.Interface.UserSection.RoleTranslate.Commands.InsertRoleTranslate;
using Accounting.Application.Interface.UserSection.RoleTranslate.Commands.UpdateRoleTranslate;
using Accounting.Application.Interface.UserSection.RoleTranslate.Queries.GetAllLanguageForRoleTranslate;
using Accounting.Application.Interface.UserSection.RoleTranslate.Queries.GetAllRoleTranslate;
using Accounting.Application.Interface.UserSection.RoleTranslate.Queries.GetRoleTranslateWithId;
using Accounting.Application.Services.UserSection.RoleTranslate.Commands.DeleteRoleTranslate;
using Accounting.Application.Services.UserSection.RoleTranslate.Commands.InsertRoleTranslate;
using Accounting.Application.Services.UserSection.RoleTranslate.Commands.UpdateRoleTranslate;
using Accounting.Application.Services.UserSection.RoleTranslate.Queries.GetAllLanguageForRoleTranslate;
using Accounting.Application.Services.UserSection.RoleTranslate.Queries.GetAllRoleTranslate;
using Accounting.Application.Services.UserSection.RoleTranslate.Queries.GetRoleTranslateWithId;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Users;

public class RoleTranslateFacad: IRoleTranslateFacad
{
    private IDataBaseContext _context;

    public RoleTranslateFacad(IDataBaseContext context)
    {
        _context = context;
    }

    private IInsertRoleTranslateService _insertRoleTranslateService;

    public IInsertRoleTranslateService insertRoleTranslateService
    {
        get
        {
            return _insertRoleTranslateService =
                _insertRoleTranslateService ?? new InsertRoleTranslateService(_context);
        }
    }

    private IUpdateRoleTranslateService _updateRoleTranslateService;

    public IUpdateRoleTranslateService updateRoleTranslateService
    {
        get
        {
            return _updateRoleTranslateService =
                _updateRoleTranslateService ?? new UpdateRoleTranslateService(_context);
        }
    }




    private IDeleteRoleTranslateService _deleteRoleTranslateService;

    public IDeleteRoleTranslateService deleteRoleTranslateService
    {
        get
        {
            return _deleteRoleTranslateService =
                _deleteRoleTranslateService ?? new DeleteRoleTranslateService(_context);
        }
    }




    private IGetAllLanguageForRoleTranslateService _getAllLanguageForRoleTranslateService;

    public IGetAllLanguageForRoleTranslateService getAllLanguageForRoleTranslateService
    {
        get
        {
            return _getAllLanguageForRoleTranslateService = _getAllLanguageForRoleTranslateService ??
                                                            new GetAllLanguageForRoleTranslateService(_context);
        }
    }




    private IGetAllRoleTranslateService _getAllRoleTranslateService;

    public IGetAllRoleTranslateService getAllRoleTranslateService
    {
        get
        {
            return _getAllRoleTranslateService =
                _getAllRoleTranslateService ?? new GetAllRoleTranslateService(_context);
        }
    }



    private IGetRoleTranslateWithIdService _getRoleTranslateWithIdService;

    public IGetRoleTranslateWithIdService getRoleTranslateWithIdService
    {
        get
        {
            return _getRoleTranslateWithIdService =
                _getRoleTranslateWithIdService ?? new GetRoleTranslateWithIdService(_context);
        }
    }
}