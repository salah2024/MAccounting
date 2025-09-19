using Accounting.Application.Interface.OtherSection.FacadPattern.Product.PropertyTranslate;
using Accounting.Application.Services.ProductSection.PropertyTranslate.Commands.DeletePropertyTranslate;
using Accounting.Application.Services.ProductSection.PropertyTranslate.Forms;
using Accounting.Application.Services.ProductSection.PropertyTranslate.Queries.GetAllPropertyTranslate;
using Accounting.Application.Services.ProductSection.PropertyTranslate.Queries.GetPropertyTranslateWithId;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Product;

[Route("api/[controller]")]
[ApiController]
    
public class PropertyTranslateController : ControllerBase
{
    private IPropertyTranslateFacad _PropertyTranslateFacad;
    public PropertyTranslateController(IPropertyTranslateFacad PropertyTranslateFacad)
    {
        _PropertyTranslateFacad = PropertyTranslateFacad;
    }
    [HttpPost]
    [Route("GetAllPropertyTranslate")]
    public ActionResult GetAllPropertyTranslate(RequestGetAllPropertyTranslateDto request)
    {
        var Result = _PropertyTranslateFacad.getAllPropertyTranslateService.GetAllPropertyTranslate(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("InsertPropertyTranslate")]
    public ActionResult InsertPropertyTranslate(NewPropertyTranslateFrm reqFrm)
    {
        var Result = _PropertyTranslateFacad.insertPropertyTranslateService.InsertPropertyTranslate(reqFrm);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("UpdatePropertyTranslate")]
    public ActionResult UpdatePropertyTranslate(UpdatePropertyTranslateFrm reqFrm)
    {
        var Result = _PropertyTranslateFacad.updatePropertyTranslateService.UpdatePropertyTranslate(reqFrm);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("DeletePropertyTranslate")]
    public ActionResult DeletePropertyTranslate(RequestDeletePropertyTranslateDto reqFrm)
    {
        var Result = _PropertyTranslateFacad.deletePropertyTranslateService.DeletePropertyTranslate(reqFrm);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetPropertyTranslateWithId")]
    public ActionResult GetPropertyTranslateWithId(RequestGetPropertyTranslateWithIdDto request)
    {
        var Result = _PropertyTranslateFacad.getPropertyTranslateWithIdService.GetPropertyTranslateWithId(request);
        return new JsonResult(Result);
    }

    [HttpGet]
    [Route("GetAllLanguageForPropertyTranslate")]
    public ActionResult GetAllLanguageForPropertyTranslate()
    {
        var Result = _PropertyTranslateFacad.getAllLanguageForPropertyTranslateService.GetAllLanguageForPropertyTranslate();
        return new JsonResult(Result);
    }

}