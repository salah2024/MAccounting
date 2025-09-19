using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Services.OtherSection.FieldsForFilter.Queries.GetAllWithObjectName;
using Accounting.Application.Services.UserSection.Role.Commands.DeleteRole;
using Accounting.Application.Services.UserSection.Role.Commands.InsertRole;
using Accounting.Application.Services.UserSection.Role.Forms;
using Accounting.Application.Services.UserSection.Role.Queries.GetAllRoles;
using Accounting.Application.Services.UserSection.Role.Queries.GetAllRolesForCheckBox;
using Accounting.Application.Services.UserSection.Role.Queries.GetRoleWithId;
using Accounting.Application.Services.UserSection.Role.Queries.ViewRoleDetails;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.UserManagement.Controllers;

[Route("api/[controller]")]
[ApiController]
    
public class RoleController : ControllerBase
{
    private readonly IRoleFacad _roleFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;
    public RoleController(IRoleFacad roleFacad
        , IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _roleFacad = roleFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }

    [HttpGet]
    [Route("GetAllRolesFieldsForFilterSearch")]
    public ActionResult GetAllRolesFieldsForFilterSearch()
    {
        RequestGetAllWithObjectNameDto request = new RequestGetAllWithObjectNameDto
        {
            ObjectName = "RolesList"
        };
        ResultDto<Dictionary<string, object>> Result =
            _fieldsForFilterFacad.getAllWithObjectNameService.GetAllWithObjectName(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllRoles")]
    public ActionResult GetAllRoles(RequestAllRolesDto Request)
    {
        Request.Page = Request.Page == 0 ? 1 : Request.Page;
        Request.PageSize = Request.PageSize == 0 ? 10 : Request.PageSize;
        ResultDto<List<ResultAllRolesDto>> Result =
            _roleFacad.getAllRolesService.GetAllRoles(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetRoleWithId")]
    public ActionResult GetRoleWithId(RequestRoleDto Request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto<ResultRoleDto> Result =
            _roleFacad.getRoleWithIdService.GetRoleWithId(Request, resultGetTokenDto);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("AddNewRole")]
    public ActionResult AddNewRole(NewRoleFrm Request)
    {
        ResultDto<ResultAddNewRoleDto> Result = _roleFacad.insertNewRoleService.InsertNewRole(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("UpdateRole")]
    public ActionResult UpdateRole(UpdateRoleFrm Request)
    {
        ResultDto Result = _roleFacad.updateRoleService.UpdateRole(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("DeleteRole")]
    public ActionResult DeleteRole(RequestDeleteRoleDto Request)
    {
        ResultDto Result = _roleFacad.deleteRoleService.DeleteRole(Request);
        return new JsonResult(Result);
    }
        
    [HttpPost]
    [Route("ViewRoleDetails")]
    public ActionResult ViewRoleDetails(RequestRoleForDetailsDto Request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto<ResultRoleForDetailsDto> Result = _roleFacad.viewRoleDetailsService.ViewRoleDetails(Request, resultGetTokenDto);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllRolesForCheckBox")]
    public ActionResult GetAllRolesForCheckBox()
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto<List<ResultAllRolesForCheckBoxDto>> Result = _roleFacad.getAllRolesForCheckBoxService.GetAllRoles(resultGetTokenDto);
        return new JsonResult(Result);
    }
}