using Accounting.Application.Interface.OtherSection.FacadPattern.Store.StorePortal;
using Accounting.Application.Services.Store.StorePortal.Queries.GetAllProductModelForOrderListing;
using Accounting.Application.Services.Store.StorePortal.Queries.StorePortalGetBrandMediaWithId;
using Accounting.Application.Services.Store.StorePortal.Queries.StorePortalGetProductModelMediaWithId;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;
using static Accounting.Application.Services.Store.StorePortal.Commands.InsertProductModelForOrderListing.InsertProductModelForOrderListingService;

namespace EndPoint.Accounting.Areas.Store;

[Route("api/[controller]")]
[ApiController]
public class StorePortalOrderListingController : ControllerBase
{
    private IStorePortalFacad _StorePortalFacad;
    public StorePortalOrderListingController(IStorePortalFacad StorePortalFacad)
    {
            _StorePortalFacad = StorePortalFacad;
        }

    [HttpPost]
    [Route("StoreGetAllProductModelForOrderListing")]
    public ActionResult StoreGetAllProductModelForOrderListing(RequestGetAllProductModelForOrderListingDto Request)
    {
            Request.Page = Request.Page == 0 ? 1 : Request.Page;
            Request.PageSize = Request.PageSize == 0 ? 10 : Request.PageSize;
            var result = _StorePortalFacad.getAllProductModelForOrderListingService.GetAllProductModelForOrderListing(Request);
            return new JsonResult(result);
        }
        
    [HttpPost]
    [Route("GetBrandForOrderListing")]
    public ActionResult GetBrandForOrderListing()
    {
            var result = _StorePortalFacad.getBrandForOrderListingService.GetBrandForOrderListing();
            return new JsonResult(result);
        }

    [HttpPost]
    [Route("GetCategoryForOrderListing")]
    public ActionResult GetCategoryForOrderListing()
    {
            var result = _StorePortalFacad.getCategoryForOrderListingService.GetCategoryForOrderListing();
            return new JsonResult(result);
        } 
        
    [HttpPost]
    [Route("InsertUpdateProductModelForOrderListing")]
    public ActionResult InsertUpdateProductModelForOrderListing(List<RequestProductModelForOrderListingDto> lstRequest)
    {
            var result = _StorePortalFacad.insertProductModelForOrderListingService.InsertUpdateProductModelForOrderListing(lstRequest);
            return new JsonResult(result);
        }

    [HttpPost]
    [Route("GetProductModelMediaWithId")]
    public ActionResult GetProductModelMediaWithId(RequestStorePortalProductModelMediaWithIdDto Request)
    {
            var Result = _StorePortalFacad.storePortalGetProductModelMediaWithIdService.StorePortalGetProductModelMediaWithId(Request);
            if (Result.IsSuccess)
            {
                if (System.IO.File.Exists(Result.Data.FilePath))
                {
                    var fileStream = System.IO.File.OpenRead(Result.Data.FilePath);
                    return File(fileStream, Result.Data.ContentType);
                }
                else
                {
                    var fileStream1 = System.IO.File.OpenRead("Medias/ProductModel/no-image.png");
                    return File(fileStream1, Result.Data.ContentType);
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
    [Route("GetBrandMediaWithId")]
    public ActionResult GetBrandMediaWithId(RequestStorePortalBrandMediaWithIdDto Request)
    {
            var Result = _StorePortalFacad.storePortalGetBrandMediaWithIdService.StorePortalGetBrandMediaWithId(Request);
            if (Result.IsSuccess)
            {
                if (System.IO.File.Exists(Result.Data.FilePath))
                {
                    var fileStream = System.IO.File.OpenRead(Result.Data.FilePath);
                    return File(fileStream, Result.Data.ContentType);
                }
                else
                {
                    var fileStream1 = System.IO.File.OpenRead("Medias/ProductModel/no-image.png");
                    return File(fileStream1, Result.Data.ContentType);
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