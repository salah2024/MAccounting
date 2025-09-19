using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;
using Accounting.Application.Interface.OtherSection.FacadPattern.Product.ProductModelStoreHouse;
using Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Forms;
using Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Commands.DeleteProductModelStoreHouse;
using Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Queries.GetAllProductModelStoreHouse;
using Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Queries.GetProductModelStoreHouseWithId;
using Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Queries.GetAllStorehouseForProductModelStorehouse;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Queries.GetUnitsForPMSHReceiptValues;
using Accounting.Common.Generate.Token;
using Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Forms.InsertMaxMinOrderPointForSH;
using Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Queries.GetMaxMinOrderPointForSHWithPMSHId;
using Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Commands.DeleteMaxMinOrderPointForSH;

namespace EndPoint.Accounting.Areas.Product;

[Route("api/[controller]")]
[ApiController]

public class ProductModelStoreHouseController : ControllerBase
{
    private IProductModelStoreHouseFacad _ProductModelStoreHouseFacad;

    public ProductModelStoreHouseController(IProductModelStoreHouseFacad ProductModelStoreHouseFacad)
    {
        _ProductModelStoreHouseFacad = ProductModelStoreHouseFacad;
    }

    [HttpPost]
    [Route("InsertNewProductModelStoreHouse")]
    public ActionResult InsertNewProductModelStoreHouse(NewProductModelStoreHouseFrm reqFrm)
    {
        var result = _ProductModelStoreHouseFacad.insertNewProductModelStoreHouseService.InsertNewProductModelStoreHouse(reqFrm);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("UpdateProductModelStoreHouse")]
    public ActionResult UpdateProductModelStoreHouse(UpdateProductModelStorehouseFrm reqFrm)
    {
        var result = _ProductModelStoreHouseFacad.updateProductModelStorehouseService.UpdateProductModelStorehouse(reqFrm);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("DeleteProductModelStoreHouse")]
    public ActionResult DeleteProductModelStoreHouse(RequestDeleteProductModelStoreHouseDto reqFrm)
    {
        var result = _ProductModelStoreHouseFacad.deleteProductModelStoreHouseService.DeleteProductModelStoreHouse(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetAllProductModelStoreHouse")]
    public ActionResult GetAllProductModelStoreHouse(RequestGetAllProductModelStoreHouseDto Request)
    {
        ResultDto<List<ResultGetAllProductModelStoreHouseDto>> result = _ProductModelStoreHouseFacad.getAllProductModelStoreHouseService.GetAllProductModelStorehouse(Request);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetAllStorehouseForProductModelStorehouse")]
    public ActionResult GetAllStorehouseForProductModelStorehouse()
    {
        ResultDto<List<ResultGetAllStorehouseForProductModelStorehouseDto>> result = _ProductModelStoreHouseFacad.getAllStorehouseForProductModelStorehouseService.GetAllStorehouseForProductModelStorehouse();
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetProductModelStoreHouseWithId")]
    public ActionResult GetProductModelStoreHouseWithId(RequestProductModelStorehouseWithIdDto Request)
    {
        ResultDto<ResultGetProductModelStorehouseWithIdDto> Result =
            _ProductModelStoreHouseFacad.getProductModelStoreHouseWithIdService.GetProductModelStoreHouseWithId(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("InsertMaxMinOrderPointForSH")]
    public ActionResult InsertMaxMinOrderPointForSH(InsertMaxMinOrderPointForSHFrm reqFrm)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto Result =
            _ProductModelStoreHouseFacad.insertMaxMinOrderPointForSHService.InsertMaxMinOrderPointForSH(reqFrm, resultGetTokenDto);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetUnitsForPMSH")]
    public ActionResult GetUnitsForPMSH(RequestUnitsForPMSHReceiptValuesDto reqFrm)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto<List<ResultUnitsForPMSHReceiptValuesDto>> Result =
            _ProductModelStoreHouseFacad.getUnitsForPMSHService.GetUnitsForPMSHReceiptValues(reqFrm, resultGetTokenDto);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetMaxMinOrderPointForSHWithPMSHId")]
    public ActionResult GetMaxMinOrderPointForSHWithPMSHId(RequestMaxMinOrderPointForSHDto reqFrm)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto<ResultMaxMinOrderPointForSHDto> Result =
            _ProductModelStoreHouseFacad.getMaxMinOrderPointForSHWithPMSHIdService.GetMaxMinOrderPointForSHWithPMSHId(reqFrm, resultGetTokenDto);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("DeleteMaxMinOrderPointForSH")]
    public ActionResult DeleteMaxMinOrderPointForSH(RequestDeleteMaxMinOrderPointForSHDto reqFrm)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto Result =
            _ProductModelStoreHouseFacad.deleteMaxMinOrderPointForSHService.DeleteMaxMinOrderPointForSH(reqFrm, resultGetTokenDto);
        return new JsonResult(Result);
    }
}