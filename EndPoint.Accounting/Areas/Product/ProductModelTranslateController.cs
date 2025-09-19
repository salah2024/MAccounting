using Accounting.Application.Interface.OtherSection.FacadPattern.Product.ProductModelTranslate;
using Accounting.Application.Services.ProductSection.ProductModelTranslate.Commands.DeleteProductModelTranslate;
using Accounting.Application.Services.ProductSection.ProductModelTranslate.Forms;
using Accounting.Application.Services.ProductSection.ProductModelTranslate.Queries.GetAllProductModelTranslate;
using Accounting.Application.Services.ProductSection.ProductModelTranslate.Queries.GetProductModelTranslateWithId;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Product;

[Route("api/[controller]")]
[ApiController]
    
public class ProductModelTranslateController : ControllerBase
{
    private IProductModelTranslateFacad _ProductModelTranslateFacad;
    public ProductModelTranslateController(IProductModelTranslateFacad ProductModelTranslateFacad)
    {
        _ProductModelTranslateFacad = ProductModelTranslateFacad;
    }
    [HttpPost]
    [Route("GetAllProductModelTranslate")]
    public ActionResult GetAllProductModelTranslate(RequestGetAllProductModelTranslateDto request)
    {
        var Result = _ProductModelTranslateFacad.getAllProductModelTranslateService.GetAllProductModelTranslate(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("InsertProductModelTranslate")]
    public ActionResult InsertProductModelTranslate(NewProductModelTranslateFrm reqFrm)
    {
        var Result = _ProductModelTranslateFacad.insertProductModelTranslateService.InsertProductModelTranslate(reqFrm);
        return new JsonResult(Result);
    } 
        
    [HttpPost]
    [Route("UpdateProductModelTranslate")]
    public ActionResult UpdateProductModelTranslate(UpdateProductModelTranslateFrm reqFrm)
    {
        var Result = _ProductModelTranslateFacad.updateProductModelTranslateService.UpdateProductModelTranslate(reqFrm);
        return new JsonResult(Result);
    } 
        
    [HttpPost]
    [Route("DeleteProductModelTranslate")]
    public ActionResult DeleteProductModelTranslate(RequestDeleteProductModelTranslateDto reqFrm)
    {
        var Result = _ProductModelTranslateFacad.deleteProductModelTranslateService.DeleteProductModelTranslate(reqFrm);
        return new JsonResult(Result);
    } 
        
    [HttpPost]
    [Route("GetProductModelTranslateWithId")]
    public ActionResult GetProductModelTranslateWithId(RequestGetProductModelTranslateWithIdDto request)
    {
        var Result = _ProductModelTranslateFacad.getProductModelTranslateWithIdService.GetProductModelTranslateWithId(request);
        return new JsonResult(Result);
    }

    [HttpGet]
    [Route("GetAllLanguageForProductModelTranslate")]
    public ActionResult GetAllLanguageForProductModelTranslate()
    {
        var Result = _ProductModelTranslateFacad.getAllLanguageForProductModelTranslateService.GetAllLanguageForProductModelTranslate();
        return new JsonResult(Result);
    }
}