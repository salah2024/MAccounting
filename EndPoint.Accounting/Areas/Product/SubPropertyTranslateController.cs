using Accounting.Application.Interface.OtherSection.FacadPattern.Product.SubPropertyTranslate;
using Accounting.Application.Services.ProductSection.SubPropertyTranslate.Commands.DeleteSubPropertyTranslate;
using Accounting.Application.Services.ProductSection.SubPropertyTranslate.Forms;
using Accounting.Application.Services.ProductSection.SubPropertyTranslate.Queries.GetAllSubPropertyTranslate;
using Accounting.Application.Services.ProductSection.SubPropertyTranslate.Queries.GetSubPropertyTranslateWithId;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Product;

[Route("api/[controller]")]
[ApiController]
   
public class SubPropertyTranslateController : ControllerBase
{
    private ISubPropertyTranslateFacad _SubPropertyTranslateFacad;

    public SubPropertyTranslateController(ISubPropertyTranslateFacad SubPropertyTranslateFacad)
    {
        _SubPropertyTranslateFacad = SubPropertyTranslateFacad;
    }
    [HttpPost]
    [Route("GetAllSubPropertyTranslate")]
    public ActionResult GetAllSubPropertyTranslate(RequestGetAllSubPropertyTranslateDto request)
    {
        var Result = _SubPropertyTranslateFacad.getAllSubPropertyTranslateService.GetAllSubPropertyTranslate(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("InsertSubPropertyTranslate")]
    public ActionResult InsertSubPropertyTranslate(NewSubPropertyTranslateFrm reqFrm)
    {
        var Result = _SubPropertyTranslateFacad.insertSubPropertyTranslateService.InsertSubPropertyTranslate(reqFrm);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("UpdateSubPropertyTranslate")]
    public ActionResult UpdateSubPropertyTranslate(UpdateSubPropertyTranslateFrm reqFrm)
    {
        var Result = _SubPropertyTranslateFacad.updateSubPropertyTranslateService.UpdateSubPropertyTranslate(reqFrm);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("DeleteSubPropertyTranslate")]
    public ActionResult DeleteSubPropertyTranslate(RequestDeleteSubPropertyTranslateDto reqFrm)
    {
        var Result = _SubPropertyTranslateFacad.deleteSubPropertyTranslateService.DeleteSubPropertyTranslate(reqFrm);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetSubPropertyTranslateWithId")]
    public ActionResult GetSubPropertyTranslateWithId(RequestGetSubPropertyTranslateWithIdDto request)
    {
        var Result = _SubPropertyTranslateFacad.getSubPropertyTranslateWithIdService.GetSubPropertyTranslateWithId(request);
        return new JsonResult(Result);
    }

    [HttpGet]
    [Route("GetAllLanguageForSubPropertyTranslate")]
    public ActionResult GetAllLanguageForSubPropertyTranslate()
    {
        var Result = _SubPropertyTranslateFacad.getAllLanguageForSubPropertyTranslateService.GetAllLanguageForSubPropertyTranslate();
        return new JsonResult(Result);
    }
}