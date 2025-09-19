using Accounting.Application.Interface.OtherSection.FacadPattern.Store.Order;
using Accounting.Application.Services.Store.Order.Queries.StoreGetProductModelMediaWithId;
using Accounting.Application.Services.Store.Order.Queries.StoreGetUserOrder;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Store;

[Route("api/[controller]")]
[ApiController]
    
public class StoreOrderController : ControllerBase
{
    private IStoreOrderFacad _StoreOrderFacad;
    public StoreOrderController(IStoreOrderFacad storeOrderFacad)
    {
        _StoreOrderFacad = storeOrderFacad;
    }

    [HttpPost]
    [Route("StoreGetUserOrder")]
    public ActionResult StoreGetUserOrder(RequestGetUserOrderDetailsDto Request)
    {
        Request.Page = Request.Page == 0 ? 1 : Request.Page;
        Request.PageSize = Request.PageSize == 0 ? 10 : Request.PageSize;
        var result = _StoreOrderFacad.storeGetUserOrderService.StoreGetUserOrder(Request);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("StoreGetProductModelMediaWithId")]
    public ActionResult StoreGetProductModelMediaWithId(RequestStoreGetProductModelMediaWithIdDto Request)
    {
        ResultDto<ResultStoreGetProductModelMediaWithIdDto> Result = 
            _StoreOrderFacad.storeGetProductModelMediaWithIdService.StoreGetProductModelMediaWithId(Request);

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