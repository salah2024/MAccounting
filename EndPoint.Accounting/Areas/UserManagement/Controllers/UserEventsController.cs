using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Services.UserSection.UserEvents.Commands.UpdateUserEventIsView;
using Accounting.Application.Services.UserSection.UserEvents.Queries.GetUserEvents;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.UserManagement.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserEventsController : ControllerBase
{
    private readonly IUserEventsFacad _userEventsFacad;

    public UserEventsController(IUserEventsFacad userEventsFacad)
    {
        _userEventsFacad = userEventsFacad;
    }
    [HttpPost]
    [Route("GetUserEvents")]
    public ActionResult GetUserEvents(UserEventsDto Request)
    {
        Request.Page = Request.Page == 0 ? 1 : Request.Page;
        Request.PageSize = Request.PageSize == 0 ? 10 : Request.PageSize;
        var Result = _userEventsFacad.getUserEventsService.GetUserEvents(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("UpdateUserEventIsView")]
    public ActionResult UpdateUserEventIsView(WorkFollowEventStateDto Request)
    {
        var Result = _userEventsFacad.updateUserEventIsViewService.UpdateUserEventIsView(Request);
        return new JsonResult(Result);
    }
}