using Accounting.Application.Interface.OtherSection.FacadPattern.Storehouse;
using Accounting.Application.Services.StorehouseSection.StorehouseArrangement.Cammands.DeleteStorehouseArrangement;
using Accounting.Application.Services.StorehouseSection.StorehouseArrangement.Cammands.DeleteStorehouseArrangementWithParentId;
using Accounting.Application.Services.StorehouseSection.StorehouseArrangement.Forms.InsertNewStorehouseArrangement;
using Accounting.Application.Services.StorehouseSection.StorehouseArrangement.Forms.UpdateStorehouseArrangement;
using Accounting.Application.Services.StorehouseSection.StorehouseArrangement.Queries.GetAllStorehouseArrangementWithStorehouseId;
using Accounting.Application.Services.StorehouseSection.StorehouseArrangement.Queries.GetGenerateCodeForStorehouseArrangementInsert;
using Accounting.Application.Services.StorehouseSection.StorehouseArrangement.Queries.GetStorehouseArrangementForDetails;
using Accounting.Application.Services.StorehouseSection.StorehouseArrangement.Queries.GetStorehouseArrangementWithId;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Storehouse;

[Route("api/[controller]")]
[ApiController]
    
public class StorehouseArrangementController : ControllerBase
{
    private IStorehouseFacad _StorehouseFacad;

    public StorehouseArrangementController(IStorehouseFacad StorehouseFacad)
    {
        _StorehouseFacad = StorehouseFacad;
    }
    [HttpPost]
    [Route("InsertNewStorehouseArrangement")]
    public ActionResult InsertNewStorehouseArrangement(NewStorehouseArrangementFrm reqFrm)
    {
        var result = _StorehouseFacad.insertNewStorehouseArrangementService.InsertNewStorehouseArrangement(reqFrm);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("UpdateStorehouseArrangement")]
    public ActionResult UpdateStorehouseArrangement(UpdateStorehouseArrangementFrm reqFrm)
    {
        var result = _StorehouseFacad.updateStorehouseArrangementService.UpdateStorehouseArrangement(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("DeleteStorehouseArrangement")]
    public ActionResult DeleteStorehouseArrangement(RequestDeleteStorehouseArrangementDto reqFrm)
    {
        var result = _StorehouseFacad.deleteStorehouseArrangementService.DeleteStorehouseArrangement(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("DeleteStorehouseArrangementWithStorehouseId")]
    public ActionResult DeleteStorehouseArrangementWithStorehouseId(RequestDeleteStorehouseArrangementWithStorehouseIdDto reqFrm)
    {
        var result = _StorehouseFacad.deleteStorehouseArrangementWithStorehouseIdService.DeleteStorehouseArrangementWithStorehouseId(reqFrm);
        return new JsonResult(result);
    }


    [HttpPost]
    [Route("GetAllStorehouseArrangementWithStorehouseId")]
    public ActionResult GetAllStorehouseArrangementWithStorehouseId(RequestGetAllStorehouseArrangementWithStorehouseIdDto requestGetAllStorehouseArrangementDto)
    {
        ResultDto<List<ResultGetAllStorehouseArrangementWithStorehouseIdDto>> result = _StorehouseFacad.getAllStorehouseArrangementWithStorehouseIdService.GetAllStorehouseArrangementWithStorehouseId(requestGetAllStorehouseArrangementDto);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetStorehouseArrangementDetails")]
    public ActionResult GetStorehouseArrangementDetails(RequestStorehouseArrangementForDetailsDto Request)
    {
        ResultDto<ResultStorehouseArrangementForDetailsDto> Result = _StorehouseFacad.getStorehouseArrangementForDetailsService.GetStorehouseArrangementForDetails(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetStorehouseArrangementWithId")]
    public ActionResult GetStorehouseArrangementWithId(RequestGetStorehouseArrangementWithIdDto Request)
    {
        ResultDto<ResultGetStorehouseArrangementWithIdDto> Result =
            _StorehouseFacad.getStorehouseArrangementWithIdService.GetStorehouseArrangementWithId(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetGenerateCodeForStorehouseArrangementInsert")]
    public ActionResult GetGenerateCodeForStorehouseArrangementInsert(RequestGetGenericCodeForStorehouseArrangementInsertDto request)
    {
        ResultDto<ResultGetGenerateCodeForStorehouseArrangementDto> Result =
            _StorehouseFacad.getGenerateCodeForStorehouseArrangementInsertService.GetGenerateCodeForStorehouseArrangementInsert(request);
        return new JsonResult(Result);
    }

}