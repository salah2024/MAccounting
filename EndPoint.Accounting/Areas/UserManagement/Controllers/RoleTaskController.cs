using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Services.UserSection.RoleTask.Commands.DeleteRoleTaskDate;
using Accounting.Application.Services.UserSection.RoleTask.Forms;
using Accounting.Application.Services.UserSection.RoleTask.Queries.GetRolesForCombo;
using Accounting.Application.Services.UserSection.RoleTask.Queries.GetRoleTaskForLoad;
using Accounting.Application.Services.UserSection.RoleTask.Queries.GetTasksForCheckBox;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.UserManagement.Controllers;

[Route("api/[controller]")]
[ApiController]
    
public class RoleTaskController : ControllerBase
{
    private readonly IRoleTaskFacad _roleTaskFacad;
    public RoleTaskController(IRoleTaskFacad roleTaskFacad)
    {
        _roleTaskFacad = roleTaskFacad;
    }

    [HttpGet]
    [Route("GetRolesForCombo")]
    public ActionResult GetRolesForCombo()
    {
        ResultDto<List<ResultAllRolesForComboDto>> Result = _roleTaskFacad.getRolesForComboService.GetRolesForCombo();
        return new JsonResult(Result);
    }
    [HttpGet]
    [Route("GetTasksForCheckBox")]
    public ActionResult GetTasksForCheckBox()
    {
        ResultDto<List<ResultAllTasksForCheckBoxDto>> Result = _roleTaskFacad.getTasksForCheckBoxService.GetTasksForCheckBox();
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetRoleTaskForLoad")]
    public ActionResult GetRoleTaskForLoad(RequestAllRoleTasksForLoadDto request)
    {
        ResultDto<List<ResultAllRoleTasksForLoadDto>> Result = _roleTaskFacad.getRoleTaskForLoadService.GetRoleTaskForLoad(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("DeleteRoleTaskDate")]
    public ActionResult DeleteRoleTaskDate(RequestDeleteRoleTaskDateDto request)
    {
        ResultDto Result = _roleTaskFacad.deleteRoleTaskDateService.DeleteRoleTaskDate(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("AddRoleTasks")]
    public ActionResult AddRoleTasks(NewRoleTaskFrm request)
    {
        ResultDto Result =
            _roleTaskFacad.insertRoleTaskService.InserRoleTask(request);
        return new JsonResult(Result);
    }
}