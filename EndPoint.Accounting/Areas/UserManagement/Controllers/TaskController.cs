using Accounting.Application.Services.OtherSection.FieldsForFilter.Queries.GetAllWithObjectName;
using Accounting.Application.Services.UserSection.Task.Queries.ViewTaskDetails;
using Accounting.Application.Services.UserSection.Task.Commands.DeleteTask;
using Accounting.Application.Services.UserSection.Task.Commands.InsertTask;
using Accounting.Application.Services.UserSection.Task.Forms;
using Accounting.Application.Services.UserSection.Task.Queries.GetAllTasks;
using Accounting.Application.Services.UserSection.Task.Queries.GetTaskWithId;
using Accounting.Application.Services.UserSection.Task.Commands.Forms;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;
using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.OtherSection.FacadPattern.ControllerAction;

namespace EndPoint.Accounting.Areas.UserManagement.Controllers;

[Route("api/[controller]")]
[ApiController]
    
public class TaskController : ControllerBase
{
    private readonly ITaskFacad _taskFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;
    private readonly IControllerActionFacad _controllerActionFacad;

    public TaskController(ITaskFacad taskFacad, IFieldsForFilterFacad fieldsForFilterFacad, IControllerActionFacad controllerActionFacad)
    {
        _taskFacad = taskFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
        _controllerActionFacad = controllerActionFacad;
    }
    [HttpGet]
    [Route("GetAllTasksFieldsForFilterSearch")]
    public ActionResult GetAllTasksFieldsForFilterSearch()
    {
        RequestGetAllWithObjectNameDto request = new RequestGetAllWithObjectNameDto
        {
            ObjectName = "TasksList"
        };
        ResultDto<Dictionary<string, object>> Result =
            _fieldsForFilterFacad.getAllWithObjectNameService.GetAllWithObjectName(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllTasks")]
    public JsonResult GetAllTasks(RequestAllTasksDto Request)
    {
        Request.Page = Request.Page == 0 ? 1 : Request.Page;
        Request.PageSize = Request.PageSize == 0 ? 10 : Request.PageSize;
        ResultDto<List<ResultAllTasksDto>> Result =
            _taskFacad.getAllTaskService.GetAllTasks(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetTaskWithId")]
    public ActionResult GetTaskWithId(RequestTaskDto Request)
    {
        ResultDto<ResultTaskDto> Result =
            _taskFacad.getTaskWithIdService.GetTaskWithId(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("AddNewTask")]
    public ActionResult AddNewTask(NewTaskFrm request)
    {
        ResultDto<ResultAddNewTaskDto> Result =
            _taskFacad.addNewTaskService.AddNewTask(request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("UpdateTask")]
    public ActionResult UpdateTask(UpdateTaskFrm Request)
    {
        ResultDto Result = _taskFacad.updateTaskService.UpdateTask(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("UpdateTaskParent")]
    public ActionResult UpdateTaskParent(UpdateTaskParentFrm Request)
    {
        ResultDto Result = _taskFacad.updateTaskParentService.UpdateTaskParent(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("DeleteTask")]
    public ActionResult DeleteTask(RequestDeleteTaskDto Request)
    {
        ResultDto Result = _taskFacad.deleteTaskService.DeleteTask(Request);
        return new JsonResult(Result);
    }
        
    [HttpPost]
    [Route("ViewTaskDetails")]
    public ActionResult ViewTaskDetails(RequestTaskForDetailsDto Request)
    {
        ResultDto<ResultTaskForDetailsDto> Result = _taskFacad.viewTaskDetailsService.ViewTaskDetails(Request);
        return new JsonResult(Result);
    }
    [HttpGet]
    [Route("GetAllRouteActionTask")]
        
    public ActionResult GetAllRouteActionTask()
    {
        var Result = _controllerActionFacad.MvcActionDiscoveryService.MvcActions;
        return new JsonResult(Result);
    }
}