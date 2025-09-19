using Accounting.Application.Services.RouteSection.Area.Commands.DeleteArea;
using Accounting.Application.Services.RouteSection.Area.Commands.InsertNewArea;
using Accounting.Application.Services.RouteSection.Area.Forms;
using Accounting.Application.Services.RouteSection.Area.GetAllArea.Queries;
using Accounting.Application.Services.RouteSection.Area.Queries.GetAllAreaForCombo;
using Accounting.Application.Services.RouteSection.Area.Queries.GetAreaWithId;
using Accounting.Application.Services.RouteSection.Area.Queries.ViewAreaDetails;
using Accounting.Application.Services.OtherSection.FieldsForFilter.Queries.GetAllWithObjectName;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;
using Accounting.Application.Interface.OtherSection.FacadPattern.Routing;
using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Common.Generate.Token;

namespace EndPoint.Accounting.Areas.RouteManagement.Controller;

[Route("api/[controller]")]
[ApiController]
    
public class AreasController : ControllerBase
{
    private readonly IAreaFacad _areaFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;
    public AreasController(IAreaFacad areaFacad
        , IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _areaFacad = areaFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }

    [HttpPost]
    [Route("GetAllAreas")]
    public ActionResult GetAllAreas(RequestGetAllAreaDto Request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        Request.Page = Request.Page == 0 ? 1 : Request.Page;
        Request.PageSize = Request.PageSize == 0 ? 10 : Request.PageSize;
        ResultDto<List<ResultGetAllAreaDto>> Result =
            _areaFacad.getAllAreaService.GetAllArea(Request,resultGetTokenDto);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllAreasForCombo")]
    public ActionResult GetAllAreasForCombo(RequestGetAllAreaForComboDto Request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto<List<ResultGetAllAreaForComboDto>> Result =
            _areaFacad.getAllAreaForComboService.GetAllAreaForCombo(Request, resultGetTokenDto);
        return new JsonResult(Result);
    }

    [HttpGet]
    [Route("GetAllAreasFieldsForFilterSearch")]
    public ActionResult GetAllAreasForFilterSearch()
    {
        RequestGetAllWithObjectNameDto request = new RequestGetAllWithObjectNameDto
        {
            ObjectName = "AreasList"
        };
        ResultDto<Dictionary<string, object>> Result =
            _fieldsForFilterFacad.getAllWithObjectNameService.GetAllWithObjectName(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAreaWithId")]
    public ActionResult GetAreaWithId(RequestAreaDto Request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto<ResultAreaDto> Result =
            _areaFacad.getAreaWithIdService.GetAreaWithId(Request, resultGetTokenDto);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("AddNewArea")]
    public ActionResult AddNewArea(NewAreaFrm Request)
    {
        ResultDto<ResultInsertNewAreaDto> Result = _areaFacad.insertNewAreaService.InsertNewArea(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("UpdateArea")]
    public ActionResult UpdateArea(UpdateAreaFrm Request)
    {
        ResultDto Result = _areaFacad.updateAreaService.UpdateArea(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("DeleteArea")]
    public ActionResult DeleteArea(RequestDeleteAreaForDetailsDto Request)
    {
        ResultDto Result = _areaFacad.deleteAreaService.DeleteArea(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("ViewAreaDetails")]
    public ActionResult ViewAreaDetails(RequestAreaForDetailsDto Request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto<ResultAreaForDetailsDto> Result = _areaFacad.viewAreaDetailsService.ViewAreaDetails(Request, resultGetTokenDto);
        return new JsonResult(Result);
    }
}