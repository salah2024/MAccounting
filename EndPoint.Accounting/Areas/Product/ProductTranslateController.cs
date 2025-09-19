using Accounting.Application.Interface.OtherSection.FacadPattern.Product.ProductTranslate;
using Accounting.Application.Services.ProductSection.ProductTranslate.Commands.DeleteProductTranslate;
using Accounting.Application.Services.ProductSection.ProductTranslate.Forms;
using Accounting.Application.Services.ProductSection.ProductTranslate.Queries.GetAllProductTranslate;
using Accounting.Application.Services.ProductSection.ProductTranslate.Queries.GetProductTranslateWithId;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Product;

[Route("api/[controller]")]
[ApiController]
    
public class ProductTranslateController : ControllerBase
{
    private IProductTranslateFacad _ProductTranslateFacad;
    public ProductTranslateController(IProductTranslateFacad ProductTranslateFacad)
    {
        _ProductTranslateFacad = ProductTranslateFacad;
    }
    [HttpPost]
    [Route("GetAllProductTranslate")]
    public ActionResult GetAllProductTranslate(RequestGetAllProductTranslateDto request)
    {
        var Result = _ProductTranslateFacad.getAllProductTranslateService.GetAllProductTranslate(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("InsertProductTranslate")]
    public ActionResult InsertProductTranslate(NewProductTranslateFrm reqFrm)
    {
        var Result = _ProductTranslateFacad.insertProductTranslateService.InsertProductTranslate(reqFrm);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("UpdateProductTranslate")]
    public ActionResult UpdateProductTranslate(UpdateProductTranslateFrm reqFrm)
    {
        var Result = _ProductTranslateFacad.updateProductTranslateService.UpdateProductTranslate(reqFrm);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("DeleteProductTranslate")]
    public ActionResult DeleteProductTranslate(RequestDeleteProductTranslateDto reqFrm)
    {
        var Result = _ProductTranslateFacad.deleteProductTranslateService.DeleteProductTranslate(reqFrm);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetProductTranslateWithId")]
    public ActionResult GetProductTranslateWithId(RequestGetProductTranslateWithIdDto request)
    {
        var Result = _ProductTranslateFacad.getProductTranslateWithIdService.GetProductTranslateWithId(request);
        return new JsonResult(Result);
    }

    [HttpGet]
    [Route("GetAllLanguageForProductTranslate")]
    public ActionResult GetAllLanguageForProductTranslate()
    {
        var Result = _ProductTranslateFacad.getAllLanguageForProductTranslateService.GetAllLanguageForProductTranslate();
        return new JsonResult(Result);
    }
}