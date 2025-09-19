using Accounting.Application.Interface.OtherSection.FacadPattern;
using Accounting.Application.Services.OtherSection.FieldsForFilter.Queries.GetAllWithObjectName;
using Accounting.Application.Services.UserSection.ToolsOnForm.Commands.DeleteToolsOnForm;
using Accounting.Application.Services.UserSection.ToolsOnForm.Forms;
using Accounting.Application.Services.UserSection.ToolsOnForm.Queries.GetAllToolsOnForm;
using Accounting.Application.Services.UserSection.ToolsOnForm.Queries.GetToolsOnFormForDetails;
using Accounting.Application.Services.UserSection.ToolsOnForm.Queries.GetToolsOnFormWithId;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.UserManagement.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class ToolsOnFormController : ControllerBase
    {
        private IToolsOnFormFacad _toolsOnFormFacad;
        private readonly IFieldsForFilterFacad _fieldsForFilterFacad;

        public ToolsOnFormController(IToolsOnFormFacad toolsOnFormFacad, IFieldsForFilterFacad fieldsForFilterFacad)
        {
            _toolsOnFormFacad = toolsOnFormFacad;
            _fieldsForFilterFacad =fieldsForFilterFacad;
        }
        [HttpGet]
        [Route("GetAllToolsOnFormFieldsForFilterSearch")]
        public ActionResult GetAllToolsOnFormFieldsForFilterSearch()
        {
            RequestGetAllWithObjectNameDto request = new RequestGetAllWithObjectNameDto
            {
                ObjectName = "ToolsOnForm"
            };
            ResultDto<Dictionary<string, object>> Result =
                _fieldsForFilterFacad.getAllWithObjectNameService.GetAllWithObjectName(request);
            return new JsonResult(Result);
        }
        [Route("GetAllToolsOnForm")]
        [HttpPost]
        public IActionResult GetAllToolsOnForm(RequestAllToolsOnFormDto Request)
        {
            Request.Page = Request.Page == 0 ? 1 : Request.Page;
            Request.PageSize = Request.PageSize == 0 ? 10 : Request.PageSize;
            var result = _toolsOnFormFacad.GetAllToolsOnFormService.GetAllToolsOnForm(Request);
            return new JsonResult(result);
        }
        [Route("AddNewToolsOnForm")]
        [HttpPost]
        public IActionResult AddNewToolsOnForm(NewToolsOnFormFrm request)
        {
            var result = _toolsOnFormFacad.AddNewToolsOnFormService
                .AddNewToolsOnForm(request);
            return new JsonResult(result);
        }
        [Route("UpdateToolsOnForm")]
        [HttpPost]
        public IActionResult UpdateToolsOnForm(UpdateToolsOnFormFrm request)
        {
            var result = _toolsOnFormFacad.UpdateToolsOnFormService.UpdateToolsOnForm(request);
            return new JsonResult(result);

        }
        [Route("DeleteToolsOnForm")]
        [HttpPost]
        public IActionResult DeleteToolsOnForm(RequestDeleteToolsOnFormDto request)
        {
            var result = _toolsOnFormFacad.DeleteToolsOnFormService.DeleteToolsOnForm(request);
            return new JsonResult(result);

        }
        [Route("GetToolsOnFormForDetails")]
        [HttpPost]
        public IActionResult GetToolsOnFormForDetails(RequestGetToolsOnFormForDetailsDto request)
        {
            var result = _toolsOnFormFacad.GetToolsOnFormForDetailsService.GetToolsOnFormForDetails(request);
            return new JsonResult(result);

        }
        [Route("GetToolsOnFormWithId")]
        [HttpPost]
        public IActionResult GetToolsOnFormWithId(RequestGetToolsOnFormWithIdDto request)
        {
            var result = _toolsOnFormFacad.GetToolsOnFormWithIdService.GetToolsOnFormWithId(request);
            return new JsonResult(result);

        }
    }
}
