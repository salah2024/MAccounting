using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.OtherSection.FacadPattern.Storehouse;
using Accounting.Application.Services.OtherSection.FieldsForFilter.Queries.GetAllWithObjectName;
using Accounting.Application.Services.StorehouseSection.Storehouse.Commands.DeleteStorehouse;
using Accounting.Application.Services.StorehouseSection.Storehouse.Forms;
using Accounting.Application.Services.StorehouseSection.Storehouse.Forms.InsertNewStorehouse;
using Accounting.Application.Services.StorehouseSection.Storehouse.Queries.GetAllStorehouse;
using Accounting.Application.Services.StorehouseSection.Storehouse.Queries.GetGenerateCodeForStorehouseInsert;
using Accounting.Application.Services.StorehouseSection.Storehouse.Queries.GetStorehouseForDetails;
using Accounting.Application.Services.StorehouseSection.Storehouse.Queries.GetStorehouseWithId;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Storehouse;

[Route("api/[controller]")]
[ApiController]
    
public class StorehouseController : ControllerBase
{
    private IStorehouseFacad _StorehouseFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;

    public StorehouseController(IStorehouseFacad StorehouseFacad, IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _StorehouseFacad = StorehouseFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }
    [HttpGet]
    [Route("GetAllStorehouseFieldsForFilterSearch")]
    public ActionResult GetAllStorehouseFieldsForFilterSearch()
    {
        RequestGetAllWithObjectNameDto request = new RequestGetAllWithObjectNameDto
        {
            ObjectName = "StorehouseList"
        };
        ResultDto<Dictionary<string, object>> Result =
            _fieldsForFilterFacad.getAllWithObjectNameService.GetAllWithObjectName(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("InsertNewStorehouse")]
    public ActionResult InsertNewStorehouse(NewStorehouseFrm reqFrm)
    {
        var result = _StorehouseFacad.insertNewStorehouseService.InsertNewStorehouse(reqFrm);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("UpdateStorehouse")]
    public ActionResult UpdateStorehouse(UpdateStorehouseFrm reqFrm)
    {
        var result = _StorehouseFacad.updateStorehouseService.UpdateStorehouse(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("DeleteStorehouse")]
    public ActionResult DeleteStorehouse(RequestDeleteStorehouseDto reqFrm)
    {
        var result = _StorehouseFacad.deleteStorehouseService.DeleteStorehouse(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetAllStorehouse")]
    public ActionResult GetAllStorehouse(RequestGetAllStorehouseDto requestGetAllStorehouseDto)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        requestGetAllStorehouseDto.Page = requestGetAllStorehouseDto.Page == 0 ? 1 : requestGetAllStorehouseDto.Page;
        requestGetAllStorehouseDto.PageSize = requestGetAllStorehouseDto.PageSize == 0 ? 10 : requestGetAllStorehouseDto.PageSize;
        ResultDto<List<ResultGetAllStorehouseDto>> result = _StorehouseFacad.getAllStorehouseService.GetAllStorehouse(requestGetAllStorehouseDto,resultGetTokenDto);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetStorehouseDetails")]
    public ActionResult GetStorehouseDetails(RequestStorehouseForDetailsDto Request)
    {
        ResultDto<ResultStorehouseForDetailsDto> Result = _StorehouseFacad.getStorehouseForDetailsService.GetStorehouseForDetails(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetStorehouseWithId")]
    public ActionResult GetStorehouseWithId(RequestGetStorehouseWithIdDto Request)
    {
        ResultDto<ResultGetStorehouseWithIdDto> Result =
            _StorehouseFacad.getStorehouseWithIdService.GetStorehouseWithId(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetGenerateCodeForStorehouseInsert")]
    public ActionResult GetGenerateCodeForStorehouseInsert()
    {
        ResultDto<ResultGetGenerateCodeForStorehouseInsertDto> Result =
            _StorehouseFacad.getGenerateCodeForStorehouseInsertService.GetGenerateCodeForStorehouseInsert();
        return new JsonResult(Result);
    }

}