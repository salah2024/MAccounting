using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Services.UserSection.UserGroupTranslate.Commands.DeleteUserGroupTranslate;
using Accounting.Application.Services.UserSection.UserGroupTranslate.Forms;
using Accounting.Application.Services.UserSection.UserGroupTranslate.Queries.GetAllUserGroupTranslate;
using Accounting.Application.Services.UserSection.UserGroupTranslate.Queries.GetUserGroupTranslateWithId;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.UserManagement.Controllers;

[Route("api/[controller]")]
[ApiController]
    
public class UserGroupTranslateController : ControllerBase
{
    private IUserGroupTranslateFacad _userGroupTranslateFacad;

    public UserGroupTranslateController(IUserGroupTranslateFacad userGroupTranslateFacad)
    {
        _userGroupTranslateFacad = userGroupTranslateFacad;
    }
    [HttpPost]
    [Route("InsertNewUserGroupTranslate")]
    public IActionResult InsertNewUserGroupTranslate(NewUserGroupTranslateFrm reqFrm)
    {
        var result = _userGroupTranslateFacad.insertUserGroupTranslateService.InsertUserGroupTranslate(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("UpdateUserGroupTranslate")]
    public IActionResult UpdateUserGroupTranslate(UpdateUserGroupTranslateFrm reqFrm)
    {
        var result = _userGroupTranslateFacad.updateUserGroupTranslateService.UpdateUserGroupTranslate(reqFrm);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("DeleteUserGroupTranslate")]
    public IActionResult DeleteUserGroupTranslate(RequestDeleteUserGroupTranslateDto reqFrm)
    {
        var result = _userGroupTranslateFacad.deleteUserGroupTranslateService.DeleteUserGroupTranslate(reqFrm);
        return new JsonResult(result);
    }
    [HttpGet]
    [Route("GetAllLanguageForUserGroupTranslate")]
    public IActionResult GetAllLanguageForUserGroupTranslate()
    {
        var result =
            _userGroupTranslateFacad.getAllLanguageFotUserGroupTranslateService
                .GetAllLanguageFotUserGroupTranslate();
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetAllUserGroupTranslate")]
    public IActionResult GetAllUserGroupTranslate(RequestGetAllUserGroupTranslateDto reqFrm)
    {
        var result =
            _userGroupTranslateFacad.getAllUserGroupTranslateService.GetAllUserGroupTranslate(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetUserGroupTranslateWithId")]
    public IActionResult GetUserGroupTranslateWithId(RequestGetUserGroupTranslateWithIdDto reqFrm)
    {
        var result =
            _userGroupTranslateFacad.getUserGroupTranslateWithIdService.GetUserGroupTranslateWithId(reqFrm);
        return new JsonResult(result);
    }
}