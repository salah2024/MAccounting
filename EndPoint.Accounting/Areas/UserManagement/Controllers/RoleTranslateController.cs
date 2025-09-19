using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Services.UserSection.RoleTranslate.Commands.DeleteRoleTranslate;
using Accounting.Application.Services.UserSection.RoleTranslate.Forms;
using Accounting.Application.Services.UserSection.RoleTranslate.Queries.GetAllRoleTranslate;
using Accounting.Application.Services.UserSection.RoleTranslate.Queries.GetRoleTranslateWithId;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.UserManagement.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RoleTranslateController : ControllerBase
{
    private IRoleTranslateFacad _roleTranslateFacad;

    public RoleTranslateController(IRoleTranslateFacad roleTranslateFacad)
    {
        _roleTranslateFacad = roleTranslateFacad;
    }


    [HttpPost]
    [Route("InsertNewRoleTranslate")]
    public IActionResult InsertNewRoleTranslate(NewRoleTranslateFrm reqFrm)
    {
        var result = _roleTranslateFacad.insertRoleTranslateService.InsertRoleTranslate(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("UpdateRoleTranslate")]
    public IActionResult UpdateRoleTranslate(UpdateRoleTranslateFrm reqFrm)
    {
        var result = _roleTranslateFacad.updateRoleTranslateService.UpdateRoleTranslate(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("DeleteRoleTranslate")]
    public IActionResult DeleteRoleTranslate(RequestDeleteRoleTranslateDto reqFrm)
    {
        var result = _roleTranslateFacad.deleteRoleTranslateService.DeleteRoleTranslate(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetAllRoleTranslate")]
    public IActionResult GetAllRoleTranslate(RequestGetAllRoleTranslateDto reqFrm)
    {
        var result = _roleTranslateFacad.getAllRoleTranslateService.GetAllRoleTranslates(reqFrm);
        return new JsonResult(result);
    }

    [HttpGet]
    [Route("GetAllLanguageForRoleTranslate")]
    public IActionResult GetAllLanguageFotRoleTranslate()
    {
        var result = _roleTranslateFacad.getAllLanguageForRoleTranslateService.GetAllLanguageForRoleTranslate();


        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetRoleTranslateWithId")]
    public IActionResult GetRoleTranslateWithId(RequestGetRoleTranslateWithIdDto reqFrm)
    {
        var result = _roleTranslateFacad.getRoleTranslateWithIdService.GetRoleTranslateWithId(reqFrm);
        return new JsonResult(result);
    }
}