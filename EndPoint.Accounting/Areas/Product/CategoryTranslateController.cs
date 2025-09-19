using Accounting.Application.Interface.OtherSection.FacadPattern.Product.CategoryTranslate;
using Accounting.Application.Services.ProductSection.CategoryTranslate.Commands.DeleteCategoryTranslate;
using Accounting.Application.Services.ProductSection.CategoryTranslate.Forms;
using Accounting.Application.Services.ProductSection.CategoryTranslate.Queries.GetAllCategoryTranslate;
using Accounting.Application.Services.ProductSection.CategoryTranslate.Queries.GetCategoryTranslateWithId;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Product;

[Route("api/[controller]")]
[ApiController]
    
public class CategoryTranslateController : ControllerBase
{
    private ICategoryTranslateFacad _CategoryTranslateFacad;
    public CategoryTranslateController(ICategoryTranslateFacad CategoryTranslateFacad)
    {
        _CategoryTranslateFacad = CategoryTranslateFacad;
    }
    [HttpPost]
    [Route("GetAllCategoryTranslate")]
    public ActionResult GetAllCategoryTranslate(RequestGetAllCategoryTranslateDto request)
    {
        var Result = _CategoryTranslateFacad.getAllCategoryTranslateService.GetAllCategoryTranslate(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("InsertCategoryTranslate")]
    public ActionResult InsertCategoryTranslate(NewCategoryTranslateFrm reqFrm)
    {
        var Result = _CategoryTranslateFacad.insertCategoryTranslateService.InsertCategoryTranslate(reqFrm);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("UpdateCategoryTranslate")]
    public ActionResult UpdateCategoryTranslate(UpdateCategoryTranslateFrm reqFrm)
    {
        var Result = _CategoryTranslateFacad.updateCategoryTranslateService.UpdateCategoryTranslate(reqFrm);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("DeleteCategoryTranslate")]
    public ActionResult DeleteCategoryTranslate(RequestDeleteCategoryTranslateDto reqFrm)
    {
        var Result = _CategoryTranslateFacad.deleteCategoryTranslateService.DeleteCategoryTranslate(reqFrm);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetCategoryTranslateWithId")]
    public ActionResult GetCategoryTranslateWithId(RequestGetCategoryTranslateWithIdDto request)
    {
        var Result = _CategoryTranslateFacad.getCategoryTranslateWithIdService.GetCategoryTranslateWithId(request);
        return new JsonResult(Result);
    }
    [HttpGet]
    [Route("GetAllLanguageForCategoryTranslate")]
    public ActionResult GetAllLanguageForCategoryTranslate()
    {
        var Result = _CategoryTranslateFacad.getAllLanguageForCategoryTranslateService.GetAllLanguageForCategoryTranslate();
        return new JsonResult(Result);
    }
}