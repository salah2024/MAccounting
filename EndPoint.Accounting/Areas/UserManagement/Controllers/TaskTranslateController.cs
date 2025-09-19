using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Services.UserSection.TaskTranslate.Commands.DeleteTaskTranslate;
using Accounting.Application.Services.UserSection.TaskTranslate.Forms;
using Accounting.Application.Services.UserSection.TaskTranslate.Queries.GetAllTaskTranslate;
using Accounting.Application.Services.UserSection.TaskTranslate.Queries.GetTaskTranslateWithId;
using Microsoft.AspNetCore.Mvc;


namespace EndPoint.Accounting.Areas.UserManagement.Controllers;

[Route("api/[controller]")]
[ApiController]
    
public class TaskTranslateController : ControllerBase
{
    private readonly ITaskTranslateFacad _taskTranslateFacad;

    public TaskTranslateController(ITaskTranslateFacad taskTranslateFacad)
    {
        _taskTranslateFacad = taskTranslateFacad;
    }

    [HttpPost]
    [Route("InsertNewTaskTranslate")]
    public IActionResult InsertNewTaskTranslate(NewTaskTranslateFrm reqFrm)
    {
        var result = _taskTranslateFacad.insertTaskTranslateService.InsertTaskTranslate(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("UpdateTaskTranslate")]
    public IActionResult UpdateTaskTranslate(UpdateTaskTranslateFrm reqFrm)
    {
        var result = _taskTranslateFacad.updateTaskTranslateService.UpdateTaskTranslate(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("DeleteTaskTranslate")]
    public IActionResult DeleteTaskTranslate(RequestDeleteTaskTranslateDto reqFrm)
    {
        var result = _taskTranslateFacad.deleteTaskTranslateService.DeleteTaskTranslate(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetAllTaskTranslate")]
    public IActionResult GetAllTaskTranslate(RequestGetAllTaskTranslateDto reqFrm)
    {
        var result = _taskTranslateFacad.getAllTaskTranslateService.GetAllTaskTranslates(reqFrm);
        return new JsonResult(result);
    }

    [HttpGet]
    [Route("GetAllLanguageForTaskTranslate")]
    public IActionResult GetAllLanguageFotTaskTranslate()
    {
        var result =
            _taskTranslateFacad.getAllLanguageForTaskTranslate.GetAllLanguageForTaskTranslate();
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetTaskTranslateWithId")]
    public IActionResult GetTaskTranslateWithId(RequestGetTaskTranslateWithIdDto reqFrm)
    {
        var result = _taskTranslateFacad.getTaskTranslateWithIdService.GetTaskTranslateWithId(reqFrm);
        return new JsonResult(result);
    }
}