using Accounting.Application.Interface.OtherSection.FacadPattern.Routing;
using Accounting.Application.Services.RouteSection.ProvinceCityTranslate.Commands.DeleteProvinceCityTranslate;
using Accounting.Application.Services.RouteSection.ProvinceCityTranslate.Forms;
using Accounting.Application.Services.RouteSection.ProvinceCityTranslate.Queries.GetAllProvinceCityTranslate;
using Accounting.Application.Services.RouteSection.ProvinceCityTranslate.Queries.GetProvinceCityTranslateWithId;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.RouteManagement.Controller;

[Route("api/[controller]")]
[ApiController]
public class ProvinceCityTranslateController : ControllerBase
{
    private IProvinceCityTranslateFacad _provinceCityTranslateFacad;

    public ProvinceCityTranslateController(IProvinceCityTranslateFacad provinceCityTranslateFacad)
    {
        _provinceCityTranslateFacad = provinceCityTranslateFacad;
    }
    [HttpPost]
    [Route("InsertNewProvinceCityTranslate")]
    public IActionResult InsertNewProvinceCityTranslate(NewProvinceCityTranslateFrm reqFrm)
    {
        var result =
            _provinceCityTranslateFacad.insertProvinceCityTranslateService.InsertProvinceCityTranslate(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("UpdateProvinceCityTranslate")]
    public IActionResult UpdateProvinceCityTranslate(UpdateProvinceCityTranslateFrm reqFrm)
    {
        var result =
            _provinceCityTranslateFacad.updateProvinceCityTranslateService.UpdateProvinceCityTranslate(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("DeleteProvinceCityTranslate")]
    public IActionResult DeleteProvinceCityTranslate(RequestDeleteProvinceCityTranslateDto reqFrm)
    {
        var result =
            _provinceCityTranslateFacad.deleteProvinceCityTranslateService.DeleteProvinceCityTranslate(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetAllProvinceCityTranslate")]
    public IActionResult GetAllProvinceCityTranslate(RequestGetAllProvinceCityTranslateDto reqFrm)
    {
        var result =
            _provinceCityTranslateFacad.getAllProvinceCityTranslateService.GetAllProvinceCityTranslates(reqFrm);
        return new JsonResult(result);
    }

    [HttpGet]
    [Route("GetAllLanguageForProvinceCityTranslate")]
    public IActionResult GetAllLanguageForProvinceCityTranslate()
    {
        var result = _provinceCityTranslateFacad.getAllLanguageForProvinceCityTranslateService
            .GetAllLanguageForProvinceCityTranslate();


        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetProvinceCityTranslateWithId")]
    public IActionResult GetProvinceCityTranslateWithId(RequestGetProvinceCityTranslateWithIdDto reqFrm)
    {
        var result = _provinceCityTranslateFacad.getProvinceCityTranslateWithIdService
            .GetProvinceCityTranslateWithId(reqFrm);
        return new JsonResult(result);
    }
}