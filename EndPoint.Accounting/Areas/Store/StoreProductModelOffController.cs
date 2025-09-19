using Accounting.Application.Interface.OtherSection.FacadPattern.Store.ProductModelOff;
using Accounting.Application.Services.Store.ProductModelOff.Queries.StoreGetAllProductModelForProductModelOff;
using Accounting.Application.Services.Store.ProductModelOff.Queries.StoreGetAllUnitsForInsertProductModelOffGift;
using Accounting.Application.Services.Store.ProductModelOff.Queries.StoreGetProductModelMediaWithIdForPMOff;
using Accounting.Application.Services.Store.ProductModelOff.Queries.StoreGetUnitForProductModelOff;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Microsoft.AspNetCore.Mvc;
using static Accounting.Application.Services.Store.ProductModelOff.Commands.StoreInsertProductModelOff.StoreInsertProductModelOffService;

namespace EndPoint.Accounting.Areas.Store;

[Route("api/[controller]")]
[ApiController]
    
public class StoreProductModelOffController : ControllerBase
{
    private IStoreProductModelOffFacad _StoreProductModelOffFacad;
    public StoreProductModelOffController(IStoreProductModelOffFacad StoreProductModelOffFacad)
    {
        _StoreProductModelOffFacad = StoreProductModelOffFacad;
    }

    [HttpPost]
    [Route("GetAllCategoriesForProducModelOff")]
        
    public ActionResult GetAllCategoriesForProducModelOff()
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        var result = _StoreProductModelOffFacad.storeGetAllCategoriesForProducModelOffService.GetCategoryForComboInProduct(resultGetTokenDto.LanguageId);
        return new JsonResult(result);
    } 
        
    [HttpPost]
    [Route("GetAllBrandFroProductModelOff")]
    public ActionResult GetAllBrandFroProductModelOff()
    {
        var result = _StoreProductModelOffFacad.storeGetAllBrandFroProductModelOffService.StoreGetAllBrandFroProductModelOff();
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetProductModelMediaWithIdForPMOff")]
    public ActionResult GetProductModelMediaWithIdForPMOff(RequestStoreGetProductModelMediaWithIdForPMOffDto Request)
    {
        var Result = _StoreProductModelOffFacad.storeGetProductModelMediaWithIdForPMOffService.GetProductModelMediaWithIdForPMOff(Request);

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

    [HttpPost]
    [Route("GetValueTypeForProductModelOff")]
        
    public ActionResult GetValueTypeForProductModelOff()
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        var result = _StoreProductModelOffFacad.getValueTypeForProductModelOffService.GetValueTypeForProductModelOff(resultGetTokenDto.LanguageId);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("InsertProductModelOff")]
    public ActionResult InsertProductModelOff(RequestInsertProductModelOffDto Request)
    {
        var result = _StoreProductModelOffFacad.storeInsertProductModelOffService.InsertProductModelOff(Request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetUnitsForInsertProductModelOffGift")]
    public ActionResult GetUnitsForInsertProductModelOffGift(RequestUnitsForInsertProductModelOffGiftsDto Request)
    {
        var result = _StoreProductModelOffFacad.storeGetAllUnitsForInsertProductModelOffGiftService.GetUnitsForInsertProductModelOffGift(Request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetUnitForInsertProductModelOff")]
    public ActionResult GetUnitForInsertProductModelOff(RequestUnitsForInsertProductModelOffDto Request)
    {
        var result = _StoreProductModelOffFacad.storeGetUnitForInsertProductModelOffService.GetUnitForInsertProductModelOff(Request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetAllProductModelForProductModelOff")]
    public ActionResult GetAllProductModelForProductModelOff(RequestGetAllProductModelForProductModelOffDto request)
    {
        request.Page = request.Page == 0 ? 1 : request.Page;
        request.PageSize = request.PageSize == 0 ? 10 : request.PageSize;
        var result = _StoreProductModelOffFacad.storeGetAllProductModelForProductModelOffService.StoreGetAllProductModel(request);
        return new JsonResult(result);
    }
}