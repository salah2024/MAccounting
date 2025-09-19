using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.OtherSection.FacadPattern.WorkFollow.WorkFlowEvent;
using Accounting.Application.Interface.OtherSection.FacadPattern.WorkFollow.WorkFollow;
using Accounting.Application.Services.OtherSection.FacadPattern.WorkFollow.WorkFlowEvent;
using Accounting.Application.Services.WorkFollowSection.WorkFollow.Forms;
using Accounting.Common.Generate.Token;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.WorkFollow
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkFlowEventController : ControllerBase
    {
        private IWorkFlowEventFacad _WorkFlowEventFacad;
        private readonly IFieldsForFilterFacad _fieldsForFilterFacad;

        public WorkFlowEventController(IWorkFlowEventFacad WorkFlowEventFacad, IFieldsForFilterFacad fieldsForFilterFacad)
        {
            _WorkFlowEventFacad = WorkFlowEventFacad;
            _fieldsForFilterFacad = fieldsForFilterFacad;
        }

        [HttpPost]
        [Route("GetAllWorkFlowEventWithUserId")]
        public ActionResult GetAllWorkFlowEventWithUserId()
        {
            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var resultGetTokenDto = ApiToken.GetDataFromToken(token);
            var result = _WorkFlowEventFacad.getAllWorkFlowEventWithUserIdService.GetAllWorkFlowEventWithUserId(resultGetTokenDto);
            return new JsonResult(result);
        }
    }
}
