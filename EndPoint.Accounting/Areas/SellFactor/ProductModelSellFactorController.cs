using Accounting.Application.Interface.OtherSection.FacadPattern.SellFactor;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Commands.DeleteProductModelSellFactor;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Forms;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllProductModelFromProductModelStock;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllProductModelInsertedInSellFactor;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllSellPricesProductModelForSellFactor;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllUnitProductForProductModelSellFactor;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetProductModelSellFactorWithId;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.SellFactor;

[Route("api/[controller]")]
[ApiController]

public class ProductModelSellFactorController : Controller
{
    private IProductModelSellFactorFacad _productModelSellFactor;

    public ProductModelSellFactorController(IProductModelSellFactorFacad productModelSellFactor)
    {
        _productModelSellFactor = productModelSellFactor;
    }
    [HttpGet]
    [Route("GetAllCategoryForProductModelSellFactor")]
    public ActionResult GetAllCategoryForProductModelSellFactor()
    {
        var Result = _productModelSellFactor.GetAllCategoryForProductModelSellFactorService
            .GetAllCategoryForProductModelSellFactor();
        return new JsonResult(Result);
    }
    //[HttpPost]
    //[Route("GetAllProductModelForProductModelSellFactor")]
    //public ActionResult GetAllProductModelForProductModelSellFactor(RequestGetAllProductModelForProductModelSellFactorDto Request)
    //{
    //    ResultDto<List<ResultGetAllProductModelFinalForProductModelSellFactorDto>> Result = _productModelSellFactor.getAllProductModelForProductModelSellFactorService
    //        .GetAllProductModelForProductModelSellFactor(Request);
    //    return new JsonResult(Result);
    //}

    [HttpPost]
    [Route("GetAllProductModelFromProductModelStock")]
    public ActionResult GetAllProductModelFromProductModelStock(RequestGetAllProductModelFromProductModelStockDto Request)
    {
        Request.Page = Request.Page == 0 ? 1 : Request.Page;
        Request.PageSize = Request.PageSize == 0 ? 10 : Request.PageSize;
        var Result = _productModelSellFactor.getAllProductModelFromProductModelStockService
            .GetAllProductModelFromProductModelStock(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllBrandForProductModelSellFactor")]
    public ActionResult GetAllBrandForProductModelSellFactor()
    {
        var Result = _productModelSellFactor.getAllBrandForProductModelSellFactorService
            .GetAllBrandForProductModelSellFactor();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllProductModelInsertedInSellFactor")]
    public ActionResult GetAllProductModelInsertedInSellFactor(RequestGetAllProductModelInsertedInSellFactorDto Request)
    {
        var Result = _productModelSellFactor.getAllProductModelInsertedInSellFactorService
            .GetAllProductModelInsertedInSellFactor(Request);
        return new JsonResult(Result);
    }

    //[HttpGet]
    //[Route("GetAllProductForProductModelSellFactorService")]
    //public ActionResult GetAllProductForProductModelSellFactorService()
    //{
    //    var Result = _productModelSellFactor.getAllProductModelForProductModelSellFactorService
    //        .GetAllProductForProductModelSellFactor();
    //    return new JsonResult(Result);
    //}

    [HttpGet]
    [Route("GetAllOffTypeForProductModelSellFactorInsert")]

    public ActionResult GetAllOffTypeForProductModelSellFactorInsert()
    {
        var Result = _productModelSellFactor.GetAllOffTypeForProductModelSellFactorInsertService
            .GetAllOffForProductModelSellFactorInsert();
        return new JsonResult(Result);
    }

    [HttpGet]
    [Route("GetAllVisitorPoorsantTypeForProductModelSellFactorInsert")]
    public ActionResult GetAllVisitorPoorsantTypeForProductModelSellFactorInsert()
    {
        var Result = _productModelSellFactor.getAllVisitorPoorsantForProductModelSellFactorInsertService
            .GetAllVisitorPoorsantTypeForProductModelSellFactorInsert();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("InsertNewProductModelSellFactor")]
    public async Task<ActionResult> InsertNewProductModelSellFactor(InsertNewProductModelSellFactorFrm request)
    {
        var result = await _productModelSellFactor.insertNewProductModelStockSellFactorService.InsertNewProductModelStockSellFactor(request);
        return Ok(result);
    }
    [HttpPost]
    [Route("GetAllProductUnitForProductModelSellFactor")]
    public ActionResult GetAllProductUnitForProductModelSellFactor(RequestGetAllUnitProductForProductModelSellFactorDto request)
    {
        var Result = _productModelSellFactor.GetAllUnitProductForProductModelSellFactorService
            .GetAllUnitProductForProductModelSellFactor(request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllSellPricesProductModelForSellFactor")]
    public ActionResult GetAllSellPricesProductModelForSellFactor(RequestGetAllSellPricesProductModelForSellFactorDto request)
    {
        var Result = _productModelSellFactor.getAllSellPricesProductModelForSellFactorService
            .GetAllSellPricesProductModelForSellFactor(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetProductModelSellFactorWithId")]
    public ActionResult GetProductModelSellFactorWithId(RequestGetProductModelSellFactorWithIdDto Request)
    {
        var Result = _productModelSellFactor.getProductModelSellFactorWithIdService
            .GetProductModelSellFactorWithId(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("UpdateProductModelSellFactor")]
    public async Task<ActionResult> UpdateProductModelSellFactor(UpdateProductModelSellFactorFrm Request)
    {
        var Result = await _productModelSellFactor.updateProductModelSellFactorService
            .UpdateProductModelSellFactor(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("DeleteProductModelSellFactor")]
    public async Task<ActionResult> DeleteProductModelSellFactor(RequestDeleteProductModelSellFactorDto Request)
    {
        var Result = await _productModelSellFactor.deleteProductModelSellFactorService
            .DeleteProductModelSellFactor(Request);
        return new JsonResult(Result);
    }
}