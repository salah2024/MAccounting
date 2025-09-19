using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.OtherSection.FacadPattern.Product.ProductModelBarCode;
using Accounting.Application.Services.ProductSection.ProductModelBarCode.Commands;
using Accounting.Application.Services.ProductSection.ProductModelBarCode.Forms;
using Accounting.Application.Services.ProductSection.ProductModelBarCode.Queries.GetAllProductModelBarCode;
using Accounting.Application.Services.ProductSection.ProductModelBarCode.Queries.GetProductModelBarCodeWithId;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Product;

[Route("api/[controller]")]
[ApiController]
    
public class ProductModelBarCodeController : ControllerBase
{
    private IProductModelBarCodeFacad _productModelBarCodeFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;

    public ProductModelBarCodeController(IProductModelBarCodeFacad productModelBarCodeFacad, IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _productModelBarCodeFacad = productModelBarCodeFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }

    [HttpPost]
    [Route("InsertNewProductModelBarCode")]
    public ActionResult InsertNewProductModelBarCode(NewProductModelBarCodeFrm reqFrm)
    {
        var result = _productModelBarCodeFacad.insertNewProductModelBarCodeService.InsertNewProductModelBarCode(reqFrm);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("UpdateProductModelBarCode")]
    public ActionResult UpdateProductModelBarCode(UpdateProductModelBarCodeFrm reqFrm)
    {
        var result = _productModelBarCodeFacad.updateProductModelBarCodeService.UpdateProductModelBarCode(reqFrm);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("DeleteProductModelBarCode")]
    public ActionResult DeleteProductModelBarCode(RequestDeleteProductModelBarcodeDto request)
    {
        var result = _productModelBarCodeFacad.deleteProductModelBarCodeService.DeleteProductModelBarCode(request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetAllProductModelBarCode")]
    public ActionResult GetAllProductModelBarCode(RequestGetAllProductModelBarCodeDto request)
    {
        ResultDto<List<ResultGetAllProductModelBarCodeDto>> result = _productModelBarCodeFacad.getAllProductModelBarCodeService.GetAllProductModelBarCode(request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetProductModelBarCodeWithId")]
    public ActionResult GetProductModelBarCodeWithId(RequestGetProductModelBarCodeWithIdDto Request)
    {
        ResultDto<ResultGetProductModelBarCodeWithIdDto> Result =
            _productModelBarCodeFacad.getProductModelBarCodeWithIdService.GetProductModelBarCodeWithId(Request);
        return new JsonResult(Result);
    }

}