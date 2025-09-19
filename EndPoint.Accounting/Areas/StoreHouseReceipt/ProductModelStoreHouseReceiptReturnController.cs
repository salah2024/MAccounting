using Accounting.Application.Interface.OtherSection.FacadPattern.SellFactor;
using Accounting.Application.Interface.OtherSection.FacadPattern.StoreHouseReceipt.ProductModelStoreHouseReceiptReturn;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactorReturn.Forms;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactorReturn.Queries.GetAllPMInsertedInSellFactorReturn;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Forms;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Queries.GetAllPMInStoreHouseReceiptReturn;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceiptReturn.Queries.GetAllProductModelInStoreHouseReceiptReturn;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.StoreHouseReceipt;

[Route("api/[controller]")]
[ApiController]
public class ProductModelStoreHouseReceiptReturnController(IProductModelStoreHouseReceiptReturnFacad productModelStoreHouseReceiptReturn) : ControllerBase
{
    private IProductModelStoreHouseReceiptReturnFacad _productModelStoreHouseReceiptReturn = productModelStoreHouseReceiptReturn;

    [HttpPost]
    [Route("getAllPMInsertedInSHRForStoreHouseReceiptReturn")]
    public async Task<ActionResult> getAllPMInsertedInSHRForStoreHouseReceiptReturn(GetAllPMInsertedInSHRForStoreHouseReceiptReturnFrm request)
    {
        var Result = await _productModelStoreHouseReceiptReturn.getAllPMInsertedInSHRForStoreHouseReceiptReturnService
            .GetAllPMInsertedInSFForStoreHouseReceiptReturn(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllPMInStoreHouseReceiptReturn")]
    public async Task<ActionResult> GetAllPMInStoreHouseReceiptReturn(RequestGetAllPMInStoreHouseReceiptReturnDto request)
    {
        var Result = await _productModelStoreHouseReceiptReturn.getAllPMInStoreHouseReceiptReturnService
            .GetAllPMInStoreHouseReceiptReturn(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("InsertNewProductModelStoreHouseReceiptReturn")]
    public async Task<ActionResult> InsertNewProductModelStoreHouseReceiptReturn(InsertNewProductModelStoreHouseReceiptReturnFrm request)
    {
        var Result = await _productModelStoreHouseReceiptReturn.insertNewProductModelStoreHouseReceiptReturnService
            .InsertNewProductModelStoreHouseReceiptReturn(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("UpdateProductModelStoreHouseReceiptReturn")]
    public async Task<ActionResult> UpdateProductModelStoreHouseReceiptReturn(UpdateProductModelStoreHouseReceiptReturnFrm request)
    {
        var Result = await _productModelStoreHouseReceiptReturn.updateProductModelStoreHouseReceiptReturnService.UpdateProductModelStoreHouseReceiptReturn(request);
        return new JsonResult(Result);
    }

}
