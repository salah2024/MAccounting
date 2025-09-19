using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.OtherSection.FacadPattern.ProductModelStoreHouseReceipt.ProductModelStoreHouseReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Commands.DeleteProductModelStoreHouseReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Commands.InsertNewProductModelStoreHouseReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Forms;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetAllProductAndProductModelForPMSHR;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetAllProductForPMSHR;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetAllProductModelStoreHouseReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetCategoryForPMSHR;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetProductModelForPMSHR;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetProductModelStoreHouseReceiptWithId;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.StoreHouseReceipt;

[Route("api/[controller]")]
[ApiController]

public class ProductModelStoreHouseReceiptController : ControllerBase
{
    private IProductModelStoreHouseReceiptFacad _ProductModelStoreHouseReceiptFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;

    public ProductModelStoreHouseReceiptController(IProductModelStoreHouseReceiptFacad ProductModelStoreHouseReceiptFacad, IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _ProductModelStoreHouseReceiptFacad = ProductModelStoreHouseReceiptFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }

    [HttpPost]
    [Route("InsertNewProductModelStoreHouseReceipt")]
    public async Task<ActionResult> InsertNewProductModelStoreHouseReceipt(InsertNewProductModelStoreHouseReceiptFrm Request)
    {
        var Result = await _ProductModelStoreHouseReceiptFacad.insertNewProductModelStoreHouseReceiptService
            .InsertNewProductModelStoreHouseReceipt(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("UpdateProductModelStoreHouseReceipt")]
    public async Task<ActionResult> UpdateProductModelStoreHouseReceipt(UpdateProductModelStoreHouseReceiptFrm Request)
    {
        ResultDto Result = await _ProductModelStoreHouseReceiptFacad.updateProductModelStoreHouseReceiptService
            .UpdateProductModelStoreHouseReceipt(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("UpdateCarryPriceProductModelSHR")]
    public ActionResult UpdateCarryPriceProductModelSHR(UpdateCarryPriceProductModelSHRFrm Request)
    {
        ResultDto Result = _ProductModelStoreHouseReceiptFacad.updateCarryPriceProductModelSHRService
            .UpdateCarryPriceProductModelSHR(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("DeleteProductModelStoreHouseReceipt")]
    public async Task<ActionResult> DeleteProductModelStoreHouseReceipt(RequestDeleteProductModelStoreHouseReceiptDto Request)
    {
        ResultDto Result = await _ProductModelStoreHouseReceiptFacad.deleteProductModelStoreHouseReceiptService
            .DeleteProductModelStoreHouseReceipt(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllProductModelStoreHouseReceipt")]
    public ActionResult GetAllProductModelStoreHouseReceipt(RequestGetAllProductModelStoreHouseReceiptDto Request)
    {
        Request.Page = Request.Page == 0 ? 1 : Request.Page;
        Request.PageSize = Request.PageSize == 0 ? 10 : Request.PageSize;
        ResultDto<ResultGetAllProductModelStoreHouseReceiptDto> Result = _ProductModelStoreHouseReceiptFacad.getAllProductModelStoreHouseReceiptService
            .GetAllProductModelStoreHouseReceipt(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetProductModelStoreHouseReceiptWithId")]
    public ActionResult GetProductModelStoreHouseReceiptWithId(RequestProductModelStoreHouseReceiptWithIdDto Request)
    {
        ResultDto<ResultProductModelStoreHouseReceiptWithIdDto> Result = _ProductModelStoreHouseReceiptFacad.getProductModelStoreHouseReceiptWithIdService
            .GetProductModelStoreHouseReceiptWithId(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetCategoryForPMSHR")]
    public ActionResult GetCategoryForPMSHR()
    {
        ResultDto<List<ResultGetCategoryForPMSHRDto>> Result =
            _ProductModelStoreHouseReceiptFacad.getCategoryForPMSHRService.GetCategoryForPMSHR();
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllProductListForPMSHR")]
    public ActionResult GetAllProductListForPMSHR(RequestGetAllProductForPMSHRDto Request)
    {
        ResultDto<List<ResultGetAllProductForPMSHRDto>> Result = _ProductModelStoreHouseReceiptFacad.getAllProductForPMSHRService
            .GetAllProductList(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetProductModelForPMSHR")]
    public ActionResult GetProductModelForPMSHR(RequestGetAllProductModelForPMSHRDto Request)
    {
        ResultDto<List<ResultGetAllProductModelForPMSHRDto>> Result = _ProductModelStoreHouseReceiptFacad.getProductModelForPMSHRService
            .GetAllProductModelList(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetTaxAndTollForInsertPMSHR")]
    public ActionResult GetTaxAndTollForInsertPMSHR()
    {
        var Result = _ProductModelStoreHouseReceiptFacad.getTaxAndTollForInsertPMSHRService
            .GetTaxAndTollForInsertPMSHR();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetPercentOrCurrencyForInsertPMSHR")]
    public ActionResult GetPercentOrCurrencyForInsertPMSHR()
    {
        var Result = _ProductModelStoreHouseReceiptFacad.getPercentOrCurrencyForInsertPMSHRService
            .GetPercentOrCurrencyForInsertPMSHR();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllBrandForProductModelStoreHouseReceipt")]
    public ActionResult GetAllBrandForProductModelStoreHouseReceipt()
    {
        var Result = _ProductModelStoreHouseReceiptFacad.getAllBrandForProductModelStoreHouseReceiptService
            .GetAllBrandForProductModelStoreHouseReceipt();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllProductAndProductModelForPMSHR")]
    public ActionResult GetAllProductAndProductModelForPMSHR(RequestGetAllProductAndProductModelForPMSHRDto Request)
    {
        Request.Page = Request.Page == 0 ? 1 : Request.Page;
        Request.PageSize = Request.PageSize == 0 ? 10 : Request.PageSize;
        ResultDto<List<ResultGetAllProductAndProductModelForPMSHRDto>> Result = _ProductModelStoreHouseReceiptFacad.getAllProductAndProductModelForPMSHRService
            .GetAllProductAndProductModelList(Request);
        return new JsonResult(Result);
    }
}