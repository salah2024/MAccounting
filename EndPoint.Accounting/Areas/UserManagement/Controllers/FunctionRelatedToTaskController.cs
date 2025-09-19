using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Service.UserSection.FunctionsRelatedToTask.Queries.GetFunctionsRelatedWithTaskId;
using Accounting.Application.Services.OtherSection.FieldsForFilter.Queries.GetAllWithObjectName;
using Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Commands.DeleteFunctionsRelatedToTask;
using Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Forms;
using Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Queries.GetAllFunctionsRelatedToTask;
using Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Queries.GetFunctionsRelatedToTaskForDetails;
using Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Queries.GetFunctionsRelatedToTaskWithId;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.UserManagement.Controller;

[Route("api/[controller]")]
[ApiController]
   
public class FunctionRelatedToTaskController : ControllerBase
{
    private IFunctionRelatedToTaskFacad _functionRelatedToTaskFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;

    public FunctionRelatedToTaskController(IFunctionRelatedToTaskFacad functionRelatedToTaskFacad, IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _functionRelatedToTaskFacad = functionRelatedToTaskFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }
    [HttpGet]
    [Route("GetAllFunctionRelatedToTaskFieldsForFilterSearch")]
    public ActionResult GetAllFunctionRelatedToTaskFieldsForFilterSearch()
    {
        RequestGetAllWithObjectNameDto request = new RequestGetAllWithObjectNameDto
        {
            ObjectName = "RelatedToTask"
        };
        ResultDto<Dictionary<string, object>> Result =
            _fieldsForFilterFacad.getAllWithObjectNameService.GetAllWithObjectName(request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllFunctionRelatedToTask")]
    public IActionResult GetAllFunctionRelatedToTask(RequestGetAllFunctionsRelatedToTaskDto Request)
    {
        Request.Page = Request.Page == 0 ? 1 : Request.Page;
        Request.PageSize = Request.PageSize == 0 ? 10 : Request.PageSize;
        var result = _functionRelatedToTaskFacad.GetAllFunctionsRelatedToTaskService.GetAllFunctionsRelatedToTask(Request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("AddNewFunctionRelatedToTask")]
    public IActionResult AddNewFunctionRelatedToTask(AddFunctionRelatedToTaskFrm request)
    {
        var result =
            _functionRelatedToTaskFacad.AddNewFunctionRelatedToTaskService.AddNewFunctionRelatedToTask(request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("UpdateFunctionRelatedToTask")]
    public IActionResult UpdateFunctionRelatedToTask(UpdateFunctionsRelatedToTaskFrm request)
    {
        var result =
            _functionRelatedToTaskFacad.UpdateFunctionsRelatedToTaskService.UpdateFunctionsRelatedToTask(request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("DeleteFunctionRelatedToTask")]
    public IActionResult DeleteFunctionRelatedToTask(RequestDeleteFunctionsRelatedToTaskDto request)
    {
        var result =
            _functionRelatedToTaskFacad.DeleteFunctionsRelatedToTaskService.DeleteFunctionRelatedToTask(request);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetFunctionRelatedToTaskForDetails")]
    public IActionResult GetFunctionRelatedToTaskForDetails(RequestGetFunctionsRelatedToTaskForDetailsDto request)
    {
        var result =
            _functionRelatedToTaskFacad.GetFunctionsRelatedToTaskForDetailsService
                .GetFunctionsRelatedToTaskForDetails(request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetFunctionRelatedToTaskWithId")]
    public IActionResult GetFunctionRelatedToTaskWithId(RequestGetFunctionsRelatedToTaskWithIdDto request)
    {
        var result =
            _functionRelatedToTaskFacad.GetFunctionsRelatedToTaskWithIdService
                .GetFunctionsRelatedToTaskWithId(request);
        return new JsonResult(result);
    }


    [HttpGet]
    [Route("GetAllNatureTypeForFunctionRelated")]
    public IActionResult GetAllNatureTypeForFunctionRelated()
    {
        var result =
            _functionRelatedToTaskFacad.GetAllNatureTypeForFunctionRelatedService
                .GetAllNatureTypeForFunctionRelated();
        return new JsonResult(result);
    }

    [HttpGet]
    [Route("GetAllToolsOnFormForFunctionRelated")]
    public IActionResult GetAllToolsOnFormForFunctionRelated()
    {
        var result =
            _functionRelatedToTaskFacad.GetAllToolsOnFormForFunctionRelatedService
                .GetAllToolsOnFormForFunctionRelated();
        return new JsonResult(result);
    }

    [HttpGet]
    [Route("GetAllTasksForFunctionRelated")]
    public IActionResult GetAllTasksForFunctionRelated()
    {
        var result =
            _functionRelatedToTaskFacad.GetAllTasksForFunctionRelatedService.GetAllTasksForFunctionRelated();
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetFunctionRelatedWithTaskId")]
    public IActionResult GetFunctionRelatedWithTaskId(RequestGetFunctionsRelatedWithTaskIdDto request)
    {
        var result =
            _functionRelatedToTaskFacad.GetFunctionsRelatedWithTaskIdService.GetFunctionsRelatedWithTaskId(request);
        return new JsonResult(result);
    }
}