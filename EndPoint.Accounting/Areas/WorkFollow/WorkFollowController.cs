using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.OtherSection.FacadPattern.WorkFollow.WorkFollow;
using Accounting.Application.Services.WorkFollowSection.WorkFollow.Commands.DeleteWorkFollow;
using Accounting.Application.Services.WorkFollowSection.WorkFollow.Forms;
using Accounting.Application.Services.WorkFollowSection.WorkFollow.Queries.GetAllRoleForWorkFollow;
using Accounting.Application.Services.WorkFollowSection.WorkFollow.Queries.GetAllUsersWithRoleIdForWorkFollow;
using Accounting.Application.Services.WorkFollowSection.WorkFollow.Queries.GetAllWorkFollow;
using Accounting.Application.Services.WorkFollowSection.WorkFollow.Queries.GetAllWorkFollowTypeForWorkFollowInsert;
using Accounting.Application.Services.WorkFollowSection.WorkFollow.Queries.GetWorkFollowReceiverType;
using Accounting.Application.Services.WorkFollowSection.WorkFollow.Queries.GetWorkFollowWithId;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.WorkFollow;

[Route("api/[controller]")]
[ApiController]
   
public class WorkFollowController : ControllerBase
{
    private IWorkFollowFacad _WorkFollowFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;

    public WorkFollowController(IWorkFollowFacad WorkFollowFacad, IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _WorkFollowFacad = WorkFollowFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }

    [HttpPost]
    [Route("InsertNewWorkFollow")]
    public ActionResult InsertNewWorkFollow(WorkFollowForInsertFrm reqFrm)
    {
        var result = _WorkFollowFacad.inserWorkFollowService.InsertWorkFollow(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("ActiveDeActiveWorkFollow")]
    public ActionResult ActiveDeActiveWorkFollow(WorkFollowForActiveDeActiveFrm reqFrm)
    {
        var result = _WorkFollowFacad.activeDeActiveWorkFollowService.WorkFollowActiveDeActiveDate(reqFrm);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("UpdateWorkFollow")]
    public ActionResult UpdateWorkFollow(WorkFollowForUpdateFrm reqFrm)
    {
        var result = _WorkFollowFacad.updateWorkFollowService.UpdateWorkFollow(reqFrm);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("DeleteWorkFollow")]
    public ActionResult DeleteWorkFollow(RequestDeleteWorkFollowDto reqFrm)
    {
        var result = _WorkFollowFacad.deleteWorkFollowService.DeleteWorkFollow(reqFrm);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetWorkFollowTypeForCombo")]
    public ActionResult GetWorkFollowTypeForCombo()
    {
        ResultDto<List<ResultAllWorkFollowTypeForWorkFollowInsertDto>> Result =
            _WorkFollowFacad.getAllWorkFollowTypeForWorkFollowInsertService.GetAllWorkFollowTypeForWorkFollowInsert();
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllWorkFollow")]
    public ActionResult GetAllWorkFollow(RequestGetAllWorkFollowDto request)
    {
        ResultDto<List<ResultGetAllWorkFollowDto>> result = _WorkFollowFacad.getAllWorkFollowService.GetAllWorkFollow(request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetWorkFollowWithId")]
    public ActionResult GetWorkFollowWithId(RequestWorkFollowWithIdDto Request)
    {
        ResultDto<ResultWorkFollowWithIdDto> Result =
            _WorkFollowFacad.getWorkFollowWithIdService.GetWorkFollowWithId(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllUsersWithRoleIdForWorkFollow")]
    public ActionResult GetAllUsersWithRoleIdForWorkFollow(RequestGetAllUsersWithRolesForWorkFollowDto Request)
    {
        ResultDto<List<ResultAllUsersForWorkFollowDto>> Result =
            _WorkFollowFacad.getAllUsersWithRoleIdForWorkFollowService.GetAllUsersWithRoleIdForWorkFollow(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetWorkFollowReceiverType")]
    public ActionResult GetWorkFollowReceiverType()
    {
        ResultDto<List<ResultGetWorkFollowReceiverTypeDto>> Result =
            _WorkFollowFacad.getWorkFollowReceiverTypeService.GetWorkFollowReceiverType();
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllRoleForWorkFollow")]
    public ActionResult GetAllRoleForWorkFollow()
    {
        ResultDto<List<ResultAllRolesForWorkFollowDto>> Result =
            _WorkFollowFacad.getAllRoleForWorkFollowService.GetAllRoleForWorkFollow();
        return new JsonResult(Result);
    }
}