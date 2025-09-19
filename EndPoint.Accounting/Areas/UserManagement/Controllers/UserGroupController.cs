using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Services.OtherSection.FieldsForFilter.Queries.GetAllWithObjectName;
using Accounting.Application.Services.UserSection.UserGroup.Commands.DeleteUserGroup;
using Accounting.Application.Services.UserSection.UserGroup.Commands.UpdateUserGroup;
using Accounting.Application.Services.UserSection.UserGroup.Forms;
using Accounting.Application.Services.UserSection.UserGroup.Queries.GetAllUserGroup;
using Accounting.Application.Services.UserSection.UserGroup.Queries.GetAllUserGroupForCheckBox;
using Accounting.Application.Services.UserSection.UserGroup.Queries.GetDetailUserGroupForEdit;
using Accounting.Application.Services.UserSection.UserGroup.Queries.GetUserGroupForDetails;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.UserManagement.Controllers;

[Route("api/[controller]")]
[ApiController]
   
public class UserGroupController : ControllerBase
{
    private IUserGroupFacad _userGroupFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;

    public UserGroupController(IUserGroupFacad userGroupFacad, IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _userGroupFacad = userGroupFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }

    [HttpGet]
    [Route("GetAllUserGroupsFieldsForFilterSearch")]
    public ActionResult GetAllUserGroupsFieldsForFilterSearch()
    {
        RequestGetAllWithObjectNameDto request = new RequestGetAllWithObjectNameDto
        {
            ObjectName = "UserGroupsList"
        };
        ResultDto<Dictionary<string, object>> Result =
            _fieldsForFilterFacad.getAllWithObjectNameService.GetAllWithObjectName(request);
        return new JsonResult(Result);
    }


    [HttpGet]
    [Route("GetAllUserGroupForCombo")]
    public ActionResult GetAllUserGroupForCombo()
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        var result = _userGroupFacad.getAllUserGroupForComboService.GetAllUserGroupForCombo(resultGetTokenDto);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("InsertUserGroup")]
    public ActionResult InsertUserGroup(UserGroupFrm userGroupFrm)
    {
        var result = _userGroupFacad.insertUserGroupService.InsertUserGroup(userGroupFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("UpdateUserGroup")]
    public ActionResult UpdateUserGroup(RequestUpdateUserGroupDto requestUpdateUserGroup)
    {
        var result = _userGroupFacad.updateUserGroupService.UpdateUserGroup(requestUpdateUserGroup);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("DeleteUserGroup")]
    public ActionResult DeleteUserGroup(RequestDeleteUserGroupDto requestDeleteUserGroupDto)
    {
        var result = _userGroupFacad.deleteUserGroupService.DeleteUserGroup(requestDeleteUserGroupDto);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetAllUserGroup")]
    public ActionResult GetAllUserGroup(RequestAllUserGroupDto request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto<List<ResultAllUserGroupDto>> result =
            _userGroupFacad.getAllUserGroupService.GetAllUserGroup(request,resultGetTokenDto);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetUserGroupForEdit")]
    public ActionResult GetUserGroupForEdit(RequestGetDetailUserGroupForEditDto requestGetDetailUserGroupForEditDto)
    {
        var result = _userGroupFacad.getDetailUserGroupForEditService.DetailUserGroupForEdit(
            requestGetDetailUserGroupForEditDto);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetUserGroupForDetails")]
    public ActionResult GetUserGroupForDetails(RequestUserGroupForDetailsDto requestGetDetailUserGroupForEditDto)
    {
        var result = _userGroupFacad.getUserGroupForDetailsService.GetUserGroupForDetails(requestGetDetailUserGroupForEditDto);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetAllUserGroupForCheckBox")]
    public ActionResult GetAllUserGroupForCheckBox()
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto<List<ResultGetAllUserGroupForCheckBoxDto>> Result = _userGroupFacad.getAllUserGroupForCheckBoxService.GetAllUserGroupForCheckBox(resultGetTokenDto);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("UpdateUserGroupParent")]
    public ActionResult UpdateUserGroupParent(UpdateUserGroupFrm Request)
    {
        ResultDto Result = _userGroupFacad.updateUserGroupParentService.UpdateUserGroupParent(Request);
        return new JsonResult(Result);
    }
}