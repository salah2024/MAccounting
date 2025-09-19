using Accounting.Application.Interface.OtherSection.FacadPattern.Store.ProductModelStock;
using Accounting.Application.Services.Store.ProductModelStock.Commands.DeleteProductModelStockOffInDate;
using Accounting.Application.Services.Store.ProductModelStock.Commands.DeleteProductModelStockOffInDateDetailsGift;
using Accounting.Application.Services.Store.ProductModelStock.Commands.DeleteProductModelStockOffInDateDetailsOff;
using Accounting.Application.Services.Store.ProductModelStock.Commands.InsertProductModelStock;
using Accounting.Application.Services.Store.ProductModelStock.Commands.StoreInsertProductModelOffForPMStock;
using Accounting.Application.Services.Store.ProductModelStock.Commands.StoreUpdateProductModelStock;
using Accounting.Application.Services.Store.ProductModelStock.Queries.GetAllProductModelPropertySubPropertyForUpdatePMStock;
using Accounting.Application.Services.Store.ProductModelStock.Queries.GetAllProductModelStock;
using Accounting.Application.Services.Store.ProductModelStock.Queries.GetAllProductModelWithCategoryIdForInsertProductModelStock;
using Accounting.Application.Services.Store.ProductModelStock.Queries.GetProductModelMediaWithIdForPMS;
using Accounting.Application.Services.Store.ProductModelStock.Queries.GetStorehouseForInsertProductModelStock;
using Accounting.Application.Services.Store.ProductModelStock.Queries.GetUnitForInsertProductModelStock;
using Accounting.Application.Services.Store.ProductModelStock.Queries.StoreGetAllUnitsForInsertProductModelStockGift;
using Accounting.Application.Services.Store.ProductModelStock.Queries.StoreGetProductModelStockWithId;
using Accounting.Application.Services.Store.ProductModelStock.Queries.StoreGetUnitForInsertProductModelStockOff;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Store;

[Route("api/[controller]")]
[ApiController]
    
public class ProductModelStockController : ControllerBase
{
    private IProductModelStockFacad _productModelStockFacad;
    public ProductModelStockController(IProductModelStockFacad productModelStockFacad)
    {
        _productModelStockFacad = productModelStockFacad;
    }

    [HttpPost]
    [Route("InsertProductModelStock")]
    public ActionResult InsertProductModelStock(InsertProductModelStockDto request)
    {
        var result = _productModelStockFacad.storeInsertProductModelStockService.InsertProductModelStock(request);
        return new JsonResult(result);
    }
        
    [HttpPost]
    [Route("UpdateProductModelStock")]
    public ActionResult UpdateProductModelStock(UpdateProductModelStockDto request)
    {
        var result = _productModelStockFacad.storeUpdateProductModelStockService.UpdateProductModelStock(request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("InsertProductModelOffForPMStock")]
    public ActionResult InsertProductModelOffForPMStock(RequestInsertProductModelOffForPMStockDto request)
    {
        var result = _productModelStockFacad.storeInsertProductModelOffForPMStockService.InsertProductModelOffForPMStock(request);
        return new JsonResult(result);
    }
        
    [HttpPost]
    [Route("GetAllProductModelWithCategoryIdForInsertProductModelStock")]
    public ActionResult GetAllProductModelWithCategoryIdForInsertProductModelStock(RequestGetProductWithCategoryIdForInsertProductModelStockDto Request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        var result = _productModelStockFacad.getAllProductModelWithCategoryIdForInsertProductModelStockService
            .GetAllProductModelWithCategoryIdForInsertProductModelStock(Request,resultGetTokenDto.LanguageId);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetBrandForInsertProductModelStock")]
    public ActionResult GetBrandForInsertProductModelStock()
    {
        var result = _productModelStockFacad.getBrandForInsertProductModelStockService
            .GetBrandForInsertProductModelStock();
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetProductModelStockWithId")]
    public ActionResult GetProductModelStockWithId(RequestGetProductModelStockWithIdDto Request)
    {
        var result = _productModelStockFacad.storeGetProductModelStockWithIdService
            .GetProductModelStockWithId(Request);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetCategoryForInsertProductModelStock")]
    public ActionResult GetCategoryForInsertProductModelStock()
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        var result = _productModelStockFacad.storeGetCategoryForInsertProductModelStockService
            .GetCategoryForInsertProductModelStock(resultGetTokenDto.LanguageId);
        return new JsonResult(result);
    } 
        
    [HttpPost]
    [Route("GetStorehouseForInsertProductModelStock")]
    public ActionResult GetStorehouseForInsertProductModelStock(RequestGetStorehouseForInsertProductModelStockDto Request)
    {
        var result = _productModelStockFacad.storeGetStorehouseForInsertProductModelStockService
            .GetStorehouseForInsertProductModelStock(Request);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetUnitForInsertProductModelStock")]
       
    public ActionResult GetUnitForInsertProductModelStock(RequestUnitForInsertProductModelStockDto Request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        var result = _productModelStockFacad.getUnitForInsertProductModelStockService
            .GetUnitForInsertProductModelStock(Request,resultGetTokenDto.LanguageId);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetUnitForInsertProductModelStockGift")]
    public ActionResult GetUnitForInsertProductModelStockGift(RequestUnitsForInsertProductModelStockGiftsDto Request)
    {
        var result = _productModelStockFacad.storeGetAllUnitsForInsertProductModelStockGiftService
            .GetAllUnitsForInsertProductModelStockGift(Request);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetAllProductModelStock")]
        
    public ActionResult GetAllProductModelStock(RequestGetAllProductModelStockDto Request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        var result = _productModelStockFacad.getAllProductModelStockService
            .GetAllProductModelStock(Request,resultGetTokenDto.LanguageId);
        return new JsonResult(result);
    } 
        
    [HttpPost]
    [Route("GetAllProductModelPropertySubPropertyForUpdatePMStock")]
    public ActionResult GetAllProductModelPropertySubPropertyForUpdatePMStock(RequestPSForUpdateProductModelStockDto Request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        var result = _productModelStockFacad.getAllProductModelPropertySubPropertyForUpdatePMStockService
            .GetAllProductModelPropertySubPropertyForUpdatePMStock(Request,resultGetTokenDto.LanguageId);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetUnitForInsertProductModelStockOff")]
    public ActionResult GetUnitForInsertProductModelStockOff(RequestUnitsForInsertProductModelStockOffDto Request)
    {
        var result = _productModelStockFacad.getUnitForInsertProductModelStockOffService
            .GetUnitForInsertProductModelStockOff(Request);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetValueTypeForProductModelStockOff")]
    public ActionResult GetValueTypeForProductModelStockOff(RequestUnitsForInsertProductModelStockOffDto Request)
    {
        var result = _productModelStockFacad.storeGetValueTypeForProductModelStockOffService
            .GetValueTypeForProductModelStockOff();
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("DeleteProductModelStockOffInDate")]
    public ActionResult DeleteProductModelStockOffInDate(RequestDeleteProductModelStockOffInDateDto Request)
    {
        var result = _productModelStockFacad.deleteProductModelStockOffInDateService
            .DeleteProductModelStockOffInDate(Request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("DeleteProductModelStockOffInDateDetailsOff")]
    public ActionResult DeleteProductModelStockOffInDateDetailsOff(RequestDeleteProductModelStockOffInDateDetailsOffDto Request)
    {
        var result = _productModelStockFacad.deleteProductModelStockOffInDateDetailsOffService
            .DeleteProductModelStockOffInDateDetailsOff(Request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("DeleteProductModelStockOffInDateDetailsGift")]
    public ActionResult DeleteProductModelStockOffInDateDetailsGift(RequestDeleteProductModelStockOffInDateDetailsGiftDto Request)
    {
        var result = _productModelStockFacad.deleteProductModelStockOffInDateDetailsGiftService
            .DeleteProductModelStockOffInDateDetailsGift(Request);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetProductModelMediaWithIdForPMStock")]
    public ActionResult GetProductModelMediaWithIdForPMStock(RequestGetProductModelMediaWithIdForPMSDto Request)
    {
        var Result = _productModelStockFacad.getProductModelMediaWithIdForPMSService.GetProductModelMediaWithIdForPMS(Request);

        if (Result.IsSuccess)
        {
            var fileStream = System.IO.File.OpenRead(Result.Data.FilePath);
            if (System.IO.File.Exists(Result.Data.FilePath))
                return File(fileStream, Result.Data.ContentType);
            else
            {
                var fileStream1 = System.IO.File.OpenRead("Medias/ProductModel/no-image.png");
                return File(fileStream, Result.Data.ContentType);
            }
        }
        else
        {
            return new JsonResult(
                new ResultDto
                {
                    IsSuccess = false,
                    Message = "file can not returned success",
                });
        }
    }
}