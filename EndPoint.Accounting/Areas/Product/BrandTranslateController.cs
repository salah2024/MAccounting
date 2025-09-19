using Accounting.Application.Interface.OtherSection.FacadPattern.Product.BrandTranslate;
using Accounting.Application.Services.ProductSection.BrandTranslate.Commands.DeleteBrandTranslate;
using Accounting.Application.Services.ProductSection.BrandTranslate.Forms;
using Accounting.Application.Services.ProductSection.BrandTranslate.Queries.GetAllBrandTranslate;
using Accounting.Application.Services.ProductSection.BrandTranslate.Queries.GetBrandTranslateWithId;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Product;

[Route("api/[controller]")]
[ApiController]
    
public class BrandTranslateController : ControllerBase
{
    private IBrandTranslateFacad _BrandTranslateFacad;
    public BrandTranslateController(IBrandTranslateFacad BrandTranslateFacad)
    {
        _BrandTranslateFacad = BrandTranslateFacad;
    }
    [HttpPost]
    [Route("GetAllBrandTranslate")]
    public ActionResult GetAllBrandTranslate(RequestGetAllBrandTranslateDto request)
    {
        var Result = _BrandTranslateFacad.getAllBrandTranslateService.GetAllBrandTranslate(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("InsertBrandTranslate")]
    public ActionResult InsertBrandTranslate(NewBrandTranslateFrm reqFrm)
    {
        var Result = _BrandTranslateFacad.insertBrandTranslateService.InsertBrandTranslate(reqFrm);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("UpdateBrandTranslate")]
    public ActionResult UpdateBrandTranslate(UpdateBrandTranslateFrm reqFrm)
    {
        var Result = _BrandTranslateFacad.updateBrandTranslateService.UpdateBrandTranslate(reqFrm);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("DeleteBrandTranslate")]
    public ActionResult DeleteBrandTranslate(RequestDeleteBrandTranslateDto reqFrm)
    {
        var Result = _BrandTranslateFacad.deleteBrandTranslateService.DeleteBrandTranslate(reqFrm);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetBrandTranslateWithId")]
    public ActionResult GetBrandTranslateWithId(RequestGetBrandTranslateWithIdDto request)
    {
        var Result = _BrandTranslateFacad.getBrandTranslateWithIdService.GetBrandTranslateWithId(request);
        return new JsonResult(Result);
    }
    [HttpGet]
    [Route("GetAllLanguageForBrandTranslate")]
    public ActionResult GetAllLanguageForBrandTranslate()
    {
        var Result = _BrandTranslateFacad.getAllLanguageForBrandTranslateService.GetAllLanguageForBrandTranslate();
        return new JsonResult(Result);
    }
}