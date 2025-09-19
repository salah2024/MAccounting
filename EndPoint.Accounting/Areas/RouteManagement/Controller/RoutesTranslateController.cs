using Accounting.Application.Interface.OtherSection.FacadPattern.Routing;
using Accounting.Application.Services.RouteSection.RouteTranslate.Commands.DaleteRouteTranslate;
using Accounting.Application.Services.RouteSection.RouteTranslate.Forms;
using Accounting.Application.Services.RouteSection.RouteTranslate.Queries.GetAllRouteTranslate;
using Accounting.Application.Services.RouteSection.RouteTranslate.Queries.GetRouteTranslateWithId;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.RouteManagement.Controller;

[Route("api/[controller]")]
[ApiController]
public class RoutesTranslateController : ControllerBase
{
    private IRouteTranslateFacad _routeTranslateFacad;

    public RoutesTranslateController(IRouteTranslateFacad routeTranslateFacad)
    {
        _routeTranslateFacad = routeTranslateFacad;
    }

    [HttpPost]
    [Route("InsertNewRouteTranslate")]
    public IActionResult InsertNewRouteTranslate(NewRouteTranslateFrm reqFrm)
    {
        var result = _routeTranslateFacad.insertRouteTranslateService.InsertRouteTranslate(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("UpdateRouteTranslate")]
    public IActionResult UpdateRouteTranslate(UpdateRouteTranslateFrm reqFrm)
    {
        var result = _routeTranslateFacad.updateRouteTranslateService.UpdateRouteTranslate(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("DeleteRouteTranslate")]
    public IActionResult DeleteRouteTranslate(RequestDeleteRouteTranslateDto reqFrm)
    {
        var result = _routeTranslateFacad.deleteRouteTranslateService.DeleteRouteTranslate(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetAllRouteTranslate")]
    public IActionResult GetAllRouteTranslate(RequestGetAllRouteTranslateDto reqFrm)
    {

        var result = _routeTranslateFacad.getAllRouteTranslateService.GetAllRouteTranslates(reqFrm);
        return new JsonResult(result);
    }

    [HttpGet]
    [Route("GetAllLanguageForRouteTranslate")]
    public IActionResult GetAllLanguageForRouteTranslate()
    {
        var result = _routeTranslateFacad.getAllLanguageForRouteTranslateService.GetAllLanguageForRouteTranslate();
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetRouteTranslateWithId")]
    public IActionResult GetRouteTranslateWithId(RequestGetRouteTranslateWithIdDto reqFrm)
    {
        var result = _routeTranslateFacad.getRouteTranslateWithIdService.GetRouteTranslateWithId(reqFrm);
        return new JsonResult(result);
    }
}