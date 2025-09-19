using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.OtherSection.FacadPattern.Routing;
using Accounting.Application.Services.RouteSection.TreeRoute.Commands.DeleteTreeRoute;
using Accounting.Application.Services.RouteSection.TreeRoute.Commands.InsertNewTreeRoute;
using Accounting.Application.Services.RouteSection.TreeRoute.Commands.UpdateTreeRoute;
using Accounting.Application.Services.RouteSection.TreeRoute.Queries.GetCountryProvinceCityAreaRouteWithId;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.RouteManagement.Controller;

[Route("api/[controller]")]
[ApiController]
    
public class TreeRouteController : ControllerBase
{
    private readonly ITreeRouteFacad _treeRouteFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;
    public TreeRouteController(ITreeRouteFacad treeRouteFacad
        , IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _treeRouteFacad = treeRouteFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }

    [HttpPost]
    [Route("GetAllTreeRoutes")]
    public ActionResult GetAllTreeRoutes()
    {
        var result = _treeRouteFacad.getAllCountryProvinceCityAreaRouteService.GetAllCountryProvinceCityAreaRoute();
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetCountryProvinceCityAreaRouteWithId")]
    public ActionResult GetCountryProvinceCityAreaRouteWithId(RequestGetCountryProvinceCityAreaRouteWithIdDto Request)
    {
        ResultDto<ResultCountryProvinceCityAreaRouteWithIdDto> Result =
            _treeRouteFacad.getCountryProvinceCityAreaRouteWithIdService.GetCountryProvinceCityAreaRouteWithId(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("InsertNewTreeRoute")]
    public ActionResult InsertNewTreeRoute(InsertNewTreeRouteDto request)
    {
        ResultDto Result =
            _treeRouteFacad.insertNewTreeRouteService.InsertNewTreeRoute(request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("UpdateTreeRoute")]
    public ActionResult UpdateTreeRoute(UpdateTreeRouteDto request)
    {
        ResultDto Result =
            _treeRouteFacad.updateTreeRouteService.UpdateTreeRoute(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("DeleteTreeRoute")]
    public ActionResult DeleteTreeRoute(RequestDeleteTreeRouteDto request)
    {
        ResultDto Result =
            _treeRouteFacad.deleteTreeRouteService.DeleteTreeRoute(request);
        return new JsonResult(Result);
    }
}