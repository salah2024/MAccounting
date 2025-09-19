using Accounting.Application.Services.DocumentSection.CostCenter.Commands.ChangeParentOfCostCenter;
using Accounting.Application.Services.DocumentSection.CostCenter.Commands.DeleteCostCenter;
using Accounting.Application.Services.DocumentSection.CostCenter.Forms;
using Accounting.Application.Services.DocumentSection.CostCenter.Queries.GetAllCostCenter;
using Accounting.Application.Services.DocumentSection.CostCenter.Queries.GetGenerateCodeForCostCenterInsert;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;
using Accounting.Application.Services.DocumentSection.CostCenter.Queries.GetAllCostCenterWithCostCenterIdForDocumentDetails;
using Accounting.Application.Services.DocumentSection.CostCenter.Queries.GetCostCenterForDetails;
using Accounting.Application.Services.DocumentSection.CostCenter.Queries.GetCostCenterWithId;
using Accounting.Application.Interface.OtherSection.FacadPattern.Document;
using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;

namespace EndPoint.Accounting.Areas.Document.CostCenter;

[Route("api/[controller]")]
[ApiController]
   
public class CostCenterController : ControllerBase
{
    private ICostCenterFacad _costCenterFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;

    public CostCenterController(ICostCenterFacad costCenterFacad, IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _costCenterFacad = costCenterFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }
    //[HttpGet]
    //[Route("GetAllCostCenterFieldsForFilterSearch")]
    //public ActionResult GetAllCostCenterFieldsForFilterSearch()
    //{
    //    RequestGetAllWithObjectNameDto request = new RequestGetAllWithObjectNameDto
    //    {
    //        ObjectName = "CostCentersList"
    //    };
    //    ResultDto<Dictionary<string, object>> Result =
    //        _fieldsForFilterFacad.getAllWithObjectNameService.GetAllWithObjectName(request);
    //    return new JsonResult(Result);
    //}
    [HttpPost]
    [Route("InsertNewCostCenter")]
    public ActionResult InsertNewCostCenter(NewCostCenterFrm reqFrm)
    {
        var result = _costCenterFacad.InsertNewCostCenterService.InsertNewCostCenter(reqFrm);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("UpdateCostCenter")]
    public ActionResult UpdateCostCenter(UpdateCostCenterFrm reqFrm)
    {
        var result = _costCenterFacad.UpdateCostCenterService.UpdateCostCenter(reqFrm);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("UpdateCostCenterParent")]
    public ActionResult UpdateCostCenterParent(UpdateCostCenterParentFrm reqFrm)
    {
        var result = _costCenterFacad.updateCostCenterParentService.UpdateCostCenterParent(reqFrm);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("DeleteCostCenter")]
    public ActionResult DeleteCostCenter(RequestDeleteCostCenterDto request)
    {
        var result = _costCenterFacad.DeleteCostCenterService.DeleteCostCenter(request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetAllCostCenter")]
    public ActionResult GetAllCostCenter()
    {
        ResultDto<List<ResultGetAllCostCenterDto>> result = _costCenterFacad.GetAllCostCenterService.GetAllCostCenter();
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetAllCostCenterWithCostCenterIdParentForDocumentDetails")]
    public ActionResult GetAllCostCenterWithCostCenterIdParentForDocumentDetails(RequestGetAllCostCenterWithCostCenterIdParentDto request)
    {
        ResultDto<List<ResultGetAllCostCenterWithCostCenterIdParentDto>> result = _costCenterFacad.getAllCostCenterWithCostCenterIdParentService.GetAllCostCenterWithCostCenterIdParent(request);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetCostCenterDetails")]
    public ActionResult GetCostCenterDetails(RequestCostCenterForDetailsDto Request)
    {
        ResultDto<ResultCostCenterForDetailsDto> Result = _costCenterFacad.GetCostCenterForDetailsService.GeCostCenterForDetails(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetCostCenterWithId")]
    public ActionResult GetCostCenterWithId(RequestCostCenterDto Request)
    {
        ResultDto<ResultCostCenterDto> Result =
            _costCenterFacad.GetCostCenterWithIdService.GetCostCenterWithId(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetGenerateCodeForInsertCostCenter")]
    public ActionResult GetGenerateCodeForInsertCostCenter(RequestGetGenerateCodeForCostCenterInsertDto request)
    {
        ResultDto<ResultGetGenerateCodeForCostCenterInsertDto> result = _costCenterFacad.GetGenericCodeForInsertService.GetGenerateCodeForCostCenterInsert(request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("ChangeParentOfCostCenter")]
    public ActionResult ChangeParentOfCostCenter(RequestChangeParentOfCostCenterDto request)
    {
        ResultDto result = _costCenterFacad.ChangeParentOfCostCenterService.changeParentOfCostCenterService(request);
        return new JsonResult(result);
    }
}