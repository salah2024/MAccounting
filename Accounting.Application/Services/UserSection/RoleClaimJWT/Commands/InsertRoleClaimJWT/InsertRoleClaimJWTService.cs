using Accounting.Application.Interface.UserSection.RoleClaimJWT.Commands.InsertRoleClaimJWT;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.UserSection.RoleClaimJWT.Forms;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.UserManager;

namespace Accounting.Application.Services.UserSection.RoleClaimJWT.Commands.InsertRoleClaimJWT;

internal class InsertRoleClaimJWTService: IInsertRoleClaimJWTService
{
    private IDataBaseContext _context;

    public InsertRoleClaimJWTService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto InsertRoleClaimJWT(NewRoleClaimJWTFrm reqFrm)
    {
            
        if (reqFrm.ClaimValue != null)
        {

            var lstRemoveItem = _context.RoleClaimJwts.Where(c => c.RoleId == reqFrm.RoleId);
            _context.RoleClaimJwts.RemoveRange(lstRemoveItem);
                
            foreach (var item in reqFrm.ClaimValue)
            {
                clsRoleClaimJWT roleClaimJwt = new clsRoleClaimJWT()
                {
                    RoleId = reqFrm.RoleId,
                    ClaimType = "PermissionDynamic",
                    ClaimValue = item.ToString()

                };
                _context.RoleClaimJwts.Add(roleClaimJwt);
            }

            _context.SaveChanges();
            return new ResultDto()
            {
                IsSuccess = true,
                Message = "insert was done correctly"
            };
        }
        else
        {
            return new ResultDto()
            {
                IsSuccess = true,
                Message = "list is empty"
            };
        }
    }
}