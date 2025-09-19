using Microsoft.AspNetCore.Mvc;
using Accounting.Common.Dto;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Queries.GetStorehouseForPMSHReceiptValues;
using Accounting.Application.Interface.OtherSection.FacadPattern.ProductModelStoreHouseReceipt.ProductModelStoreHouseReceiptValues;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Queries.GetProductModelStoreHouseReceiptValuesWithId;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Forms;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Commands.InsertNewProductModelStoreHouseReceiptValues;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Queries.GetUnitsForPMSHReceiptValues;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Queries.GetAllProductModelStoreHouseReceiptValues;
using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Queries.GetAllCountRelateUnitBaseForPMSHRV;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Commands.DeleteProductModelStoreHouseReceiptValues;
using Accounting.Common.Generate.Token;

namespace EndPoint.Accounting.Areas.StoreHouseReceipt;

[Route("api/[controller]")]
[ApiController]
    
public class ProductModelStoreHouseReceiptValuesController : ControllerBase
{
    private IProductModelStoreHouseReceiptValuesFacad _ProductModelStoreHouseReceiptValuesFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;

    public ProductModelStoreHouseReceiptValuesController(IProductModelStoreHouseReceiptValuesFacad ProductModelStoreHouseReceiptValuesFacad, IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _ProductModelStoreHouseReceiptValuesFacad = ProductModelStoreHouseReceiptValuesFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }
    [HttpPost]
    [Route("InsertNewProductModelStoreHouseReceiptValues")]
    public ActionResult InsertNewProductModelStoreHouseReceiptValues(InsertNewProductModelStoreHouseReceiptValuesFrm Request)
    {
        ResultDto<ProductModelStoreHouseReceiptValuesDto> Result = _ProductModelStoreHouseReceiptValuesFacad.insertNewProductModelStoreHouseReceiptValuesService
            .InsertNewProductModelStoreHouseReceiptValues(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("UpdateProductModelStoreHouseReceiptValues")]
    public ActionResult UpdateProductModelStoreHouseReceiptValues(UpdateProductModelStoreHouseReceiptValuesFrm Request)
    {
        ResultDto Result = _ProductModelStoreHouseReceiptValuesFacad.updateProductModelStoreHouseReceiptValuesService
            .UpdateProductModelStoreHouseReceiptValues(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("DeleteProductModelStoreHouseReceiptValues")]
    public ActionResult DeleteProductModelStoreHouseReceiptValues(RequestDeleteProductModelStoreHouseReceiptValuesDto Request)
    {
        ResultDto Result = _ProductModelStoreHouseReceiptValuesFacad.deleteProductModelStoreHouseReceiptValuesService
            .DeleteProductModelStoreHouseReceiptValues(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetStorehouseForPMSHReceiptValues")]
    public ActionResult GetStorehouseForPMSHReceiptValues(RequestStorehouseForPMSHReceiptValuesDto Request)
    {
        ResultDto<List<ResultStorehouseForPMSHReceiptValuesDto>> Result = _ProductModelStoreHouseReceiptValuesFacad.getStorehouseForPMSHReceiptValuesService
            .GetStorehouseForPMSHReceiptValues(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetProductModelStoreHouseReceiptValuesWithId")]
    public ActionResult GetProductModelStoreHouseReceiptValuesWithId(RequestProductModelStoreHouseReceiptValuesWithIdDto Request)
    {
        ResultDto<ResultProductModelStoreHouseReceiptValuesWithIdDto> Result = _ProductModelStoreHouseReceiptValuesFacad.getProductModelStoreHouseReceiptValuesWithIdService
            .GetProductModelStoreHouseReceiptValuesWithId(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetUnitsForPMSHReceiptValues")]
    public ActionResult GetUnitsForPMSHReceiptValues(RequestUnitsForPMSHReceiptValuesDto Request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto<List<ResultUnitsForPMSHReceiptValuesDto>> Result = _ProductModelStoreHouseReceiptValuesFacad.getUnitsForPMSHReceiptValuesService
            .GetUnitsForPMSHReceiptValues(Request, resultGetTokenDto);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllProductModelStoreHouseReceiptValues")]
    public ActionResult GetAllProductModelStoreHouseReceiptValues(RequestProductModelStoreHouseReceiptValuesDto Request)
    {
        ResultDto<List<ResultGetAllProductModelStoreHouseReceiptValuesDto>> Result = _ProductModelStoreHouseReceiptValuesFacad.getAllProductModelStoreHouseReceiptValuesService
            .GetAllProductModelStoreHouseReceiptValues(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllCountRelateUnitBaseForPMSHRV")]
    public ActionResult GetAllCountRelateUnitBaseForPMSHRV(RequestGetAllCountRelateUnitBaseForPMSHRVDto Request)
    {
        ResultDto<ResultGetAllCountRelateUnitBaseForPMSHRVDto> Result = _ProductModelStoreHouseReceiptValuesFacad.getAllCountRelateUnitBaseForPMSHRVService
            .GetAllCountRelateUnitBaseForPMSHRV(Request);
        return new JsonResult(Result);
    }
}