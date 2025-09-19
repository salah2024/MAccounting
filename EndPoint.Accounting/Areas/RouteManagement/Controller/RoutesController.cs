using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.OtherSection.FacadPattern.Routing;
using Accounting.Application.Services.OtherSection.FieldsForFilter.Queries.GetAllWithObjectName;
using Accounting.Application.Services.RouteSection.Route.Commands.DeleteRoute;
using Accounting.Application.Services.RouteSection.Route.Commands.InsertNewRoute;
using Accounting.Application.Services.RouteSection.Route.Forms;
using Accounting.Application.Services.RouteSection.Route.GetAllRoute.Queries;
using Accounting.Application.Services.RouteSection.Route.Queries.GetAllRouteForCombo;
using Accounting.Application.Services.RouteSection.Route.Queries.GetRouteWithId;
using Accounting.Application.Services.RouteSection.Route.Queries.ViewRouteDetails;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.RouteManagement.Controller;

[Route("api/[controller]")]
[ApiController]
    
public class RoutesController : ControllerBase
{
    private readonly IRouteFacad _routeFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;
    public RoutesController(IRouteFacad routeFacad
        , IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _routeFacad = routeFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }

    [HttpPost]
    [Route("GetAllRoutes")]
    public ActionResult GetAllRoutes(RequestGetAllRouteDto Request)
    {
        Request.Page = Request.Page == 0 ? 1 : Request.Page;
        Request.PageSize = Request.PageSize == 0 ? 10 : Request.PageSize;
        ResultDto<List<ResultGetAllRouteDto>> Result =
            _routeFacad.getAllRouteService.GetAllRoute(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllRoutesForCombo")]
    public ActionResult GetAllRoutesForCombo(RequestGetAllRouteForComboDto Request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);

        ResultDto<List<ResultGetAllRouteForComboDto>> Result =
            _routeFacad.getAllRouteForComboService.GetAllRouteForCombo(Request, resultGetTokenDto);
        return new JsonResult(Result);
    }

    [HttpGet]
    [Route("GetAllRoutesFieldsForFilterSearch")]
    public ActionResult GetAllRoutesForFilterSearch()
    {
        RequestGetAllWithObjectNameDto request = new RequestGetAllWithObjectNameDto
        {
            ObjectName = "RoutesList"
        };
        ResultDto<Dictionary<string, object>> Result =
            _fieldsForFilterFacad.getAllWithObjectNameService.GetAllWithObjectName(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetRouteWithId")]
    public ActionResult GetRouteWithId(RequestRouteDto Request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto<ResultRouteDto> Result =
            _routeFacad.getRouteWithIdService.GetRouteWithId(Request, resultGetTokenDto);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("AddNewRoute")]
    public ActionResult AddNewRoute(NewRouteFrm Request)
    {
        ResultDto<ResultInsertNewRouteDto> Result = _routeFacad.insertNewRouteService.InsertNewRoute(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("UpdateRoute")]
    public ActionResult UpdateRoute(UpdateRouteFrm Request)
    {
        ResultDto Result = _routeFacad.updateRouteService.UpdateRoute(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("DeleteRoute")]
    public ActionResult DeleteRoute(RequestDeleteRouteDto Request)
    {
        ResultDto Result = _routeFacad.deleteRouteService.DeleteRoute(Request);
        return new JsonResult(Result);
    }
        
    [HttpPost]
    [Route("ViewRouteDetails")]
    public ActionResult ViewRouteDetails(RequestRouteForDetailsDto Request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto<ResultRouteForDetailsDto> Result = _routeFacad.viewRouteDetailsService.ViewRouteDetails(Request,resultGetTokenDto);
        return new JsonResult(Result);
    }

}