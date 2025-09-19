using Accounting.Application.Interface.OtherSection.FacadPattern.Routing;
using Accounting.Application.Services.RouteSection.AreaTranslate.Commands.DeleteAreaTranslate;
using Accounting.Application.Services.RouteSection.AreaTranslate.Forms;
using Accounting.Application.Services.RouteSection.AreaTranslate.Queries.GetAllAreaTranslate;
using Accounting.Application.Services.RouteSection.AreaTranslate.Queries.GetAreaTranslateWithId;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.RouteManagement.Controller;

[Route("api/[controller]")]
[ApiController]
public class AreasTranslateController : ControllerBase
{
    private IAreaTranslateFacad _areaTranslateFacad;

    public AreasTranslateController(IAreaTranslateFacad areaTranslateFacad)
    {
        _areaTranslateFacad = areaTranslateFacad;
    }
    [HttpPost]
    [Route("InsertNewAreaTranslate")]
    public IActionResult InsertNewAreaTranslate(NewAreaTranslateFrm reqFrm)
    {
        var result = _areaTranslateFacad.insertAreaTranslateService.InsertAreaTranslate(reqFrm);


        return new JsonResult(result);
    }

    [HttpPost]
    [Route("UpdateAreaTranslate")]
    public IActionResult UpdateAreaTranslate(UpdateAreaTranslateFrm reqFrm)
    {
        var result = _areaTranslateFacad.updateAreaTranslateService.UpdateAreaTranslate(reqFrm);


        return new JsonResult(result);
    }

    [HttpPost]
    [Route("DeleteAreaTranslate")]
    public IActionResult DeleteAreaTranslate(RequestDeleteAreaTranslateDto reqFrm)
    {
        var result = _areaTranslateFacad.deleteAreaTranslateService.DeleteAreaTranslate(reqFrm);


        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetAllAreaTranslate")]
    public IActionResult GetAllAreaTranslate(RequestGetAllAreaTranslateDto reqFrm)
    {
        var result = _areaTranslateFacad.getAllAreaTranslateService.GetAllAreaTranslates(reqFrm);


        return new JsonResult(result);
    }

    [HttpGet]
    [Route("GetAllLanguageForAreaTranslate")]
    public IActionResult GetAllLanguageForAreaTranslate()
    {
        var result = _areaTranslateFacad.getAllLanguageForAreaTranslateService.GetAllLanguageForAreaTranslate();




        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetAreaTranslateWithId")]
    public IActionResult GetAreaTranslateWithId(RequestGetAreaTranslateWithIdDto reqFrm)
    {
        var result = _areaTranslateFacad.getAreaTranslateWithIdService.GetAreaTranslateWithId(reqFrm);
        return new JsonResult(result);
    }
}