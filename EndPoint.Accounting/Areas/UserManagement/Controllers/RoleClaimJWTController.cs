using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Services.UserSection.RoleClaimJWT.Forms;
using Accounting.Application.Services.UserSection.RoleClaimJWT.Queries.GetRoleClaimJWTWithRoleId;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.UserManagement.Controllers;

[Route("api/[controller]")]
[ApiController]
    
public class RoleClaimJWTController : ControllerBase
{
    private IRoleClaimJWTFacad _roleClaimJwt;

    public RoleClaimJWTController(IRoleClaimJWTFacad roleClaimJwt)
    {
        _roleClaimJwt = roleClaimJwt;
    }
    [HttpPost]
    [Route("AddRoleClaim")]
      
    public IActionResult AddRoleClaim(NewRoleClaimJWTFrm reqFrm)
    {
        var result = _roleClaimJwt.insertRoleClaimJWTService.InsertRoleClaimJWT(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetRoleClaimWithRoleId")]
    public IActionResult GetRoleClaimWithRoleId(RequestGetRoleClaimJWTWithRoleIdDto reqFrm)
    {
        var result = _roleClaimJwt.getRoleClaimJWTWithRoleIdService.GetRoleClaimJWTWithRoleId(reqFrm);
        return new JsonResult(result);
    }
}