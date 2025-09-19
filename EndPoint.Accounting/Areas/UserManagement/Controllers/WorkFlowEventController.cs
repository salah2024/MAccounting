using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.WorkFollow.WorkFlowEvent;
using Accounting.Common.Generate.Token;
using Microsoft.AspNetCore.Mvc;
using Accounting.Application.Services.WorkFollowSection.WorkFlowEvent.Commands.WorkFlowEventConfirmReject;
using Accounting.Application.Services.WorkFollowSection.WorkFollowEvent.Commands.WorkFlowEventWithOutIdea;

namespace EndPoint.Accounting.Areas.UserManagement.Controllers;

[Route("api/[controller]")]
[ApiController]
public class WorkFlowEventController : ControllerBase
{
    private IDataBaseContext _context;
    private readonly IWorkFlowEventFacad _workFlowEventFacad;

    public WorkFlowEventController(IWorkFlowEventFacad workFlowEventFacad, IDataBaseContext context)
    {
            _workFlowEventFacad = workFlowEventFacad;
            _context = context;
        }
    [HttpPost]
    [Route("WorkFlowEventWithOutIdea")]
    public ActionResult WorkFlowEventWithOutIdea(WorkFlowEventWithOutIdeaDto Request)
    {
            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var resultGetTokenDto = ApiToken.GetDataFromToken(token);
            var Result = _workFlowEventFacad.workFlowEventWithOutIdeaService.WorkFlowEventWithOutIdea(Request, resultGetTokenDto);
            return new JsonResult(Result);
        }

    [HttpPost]
    [Route("GetAllWorkFlowEventWithUserId")]
    public ActionResult GetAllWorkFlowEventWithUserId()
    {
            var Result = _workFlowEventFacad.getAllWorkFlowEventWithUserIdService.GetAllWorkFlowEventWithUserId();
            return new JsonResult(Result);
        }

    [HttpPost]
    [Route("WorkFlowConfirmReject")]
    public ActionResult WorkFlowConfirmReject(WorkFlowEventConfirmRejectDto Request)
    {
            var Result = _workFlowEventFacad.workFlowEventConfirmRejectService.WorkFlowEventConfirmReject(Request);
            return new JsonResult(Result);
        }
}