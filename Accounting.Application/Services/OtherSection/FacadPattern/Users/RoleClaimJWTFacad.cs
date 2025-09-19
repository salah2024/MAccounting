using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.RoleClaimJWT.Commands.InsertRoleClaimJWT;
using Accounting.Application.Interface.UserSection.RoleClaimJWT.Queries.GetRoleClaimJWTWithRoleId;
using Accounting.Application.Services.UserSection.RoleClaimJWT.Commands.InsertRoleClaimJWT;
using Accounting.Application.Services.UserSection.RoleClaimJWT.Queries.GetRoleClaimJWTWithId;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Users;

public class RoleClaimJWTFacad: IRoleClaimJWTFacad
{
    private IDataBaseContext _context;

    public RoleClaimJWTFacad(IDataBaseContext context)
    {
        _context = context;
    }

    private IInsertRoleClaimJWTService _insertRoleClaimJWTService;

    public IInsertRoleClaimJWTService insertRoleClaimJWTService
    {
        get
        {
            return _insertRoleClaimJWTService =
                _insertRoleClaimJWTService ?? new InsertRoleClaimJWTService(_context);
        }
    }

    private IGetRoleClaimJWTWithRoleIdService _getRoleClaimJWTWithRoleIdService;

    public IGetRoleClaimJWTWithRoleIdService getRoleClaimJWTWithRoleIdService
    {
        get
        {
            return _getRoleClaimJWTWithRoleIdService = _getRoleClaimJWTWithRoleIdService ??
                                                       new GetRoleClaimJWTWithRoleIdService(_context);
        }
    }


}