using Accounting.Application.Interface.OtherSection.FacadPattern.Product.Brand;
using Accounting.Application.Services.ProductSection.Brand.Commands.DeleteBrand;
using Accounting.Application.Services.ProductSection.Brand.Commands.DeleteBrandMedia;
using Accounting.Application.Services.ProductSection.Brand.Commands.DisplayBrand;
using Accounting.Application.Services.ProductSection.Brand.Forms;
using Accounting.Application.Services.ProductSection.Brand.Queries.GetAllBrand;
using Accounting.Application.Services.ProductSection.Brand.Queries.GetAllBrandMedia;
using Accounting.Application.Services.ProductSection.Brand.Queries.GetBrandMediaWithId;
using Accounting.Application.Services.ProductSection.Brand.Queries.GetBrandWithId;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Product;

[Route("api/[controller]")]
[ApiController]
   
public class BrandController : ControllerBase
{
    private IBrandFacad _brandFacad;
    public BrandController(IBrandFacad brandFacad)
    {
        _brandFacad = brandFacad;
    }

    [HttpPost]
    [Route("InsertNewBrand")]
    public ActionResult InsertNewBrand(NewBrandFrm reqFrm)
    {
        var result = _brandFacad.insertNewBrandService.InsertNewBrand(reqFrm);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("UpdateBrand")]
    public ActionResult UpdateBrand(UpdateBrandFrm reqFrm)
    {
        var result = _brandFacad.updateBrandService.UpdateBrand(reqFrm);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("DeleteBrand")]
    public ActionResult DeleteBrand(RequestDeleteBrandDto reqFrm)
    {
        var result = _brandFacad.deleteBrandService.DeleteBrand(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("InsertBrandMedia")]
    public ActionResult InsertBrandMedia([FromForm] NewBrandMediaFrm Request)
    {
        ResultDto Result =
            _brandFacad.insertBrandMediaService.InsertBrandMedia(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetBrandWithId")]
    public ActionResult GetBrandWithId(RequestBrandWithIdDto Request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto<ResultGetBrandWithIdDto> Result =
            _brandFacad.getBrandWithIdService.GetBrandWithId(Request,resultGetTokenDto);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("DeleteBrandMedia")]
    public ActionResult DeleteBrandMedia(RequestDeleteBrandMediaDto Request)
    {
        ResultDto Result =
            _brandFacad.deleteBrandMediaService.DeleteBrandMedia(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllBrand")]
    public ActionResult GetAllBrand(RequestGetAllBrandDto Request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        Request.Page = Request.Page == 0 ? 1 : Request.Page;
        Request.PageSize = Request.PageSize == 0 ? 10 : Request.PageSize;
        ResultDto<List<ResultGetAllBrandDto>> result = _brandFacad.getAllBrandService.GetAllBrand(Request, resultGetTokenDto);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetAllBrandMedia")]
    public ActionResult GetAllBrandMedia(RequestGetAllBrandMediaDto Request)
    {
        ResultDto<List<ResultGetAllBrandMediaDto>> Result =
            _brandFacad.getAllBrandMediaService.GetAllBrandMedia(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetBrandMediaWithId")]
    public ActionResult GetBrandMediaWithId(RequestBrandMediaWithIdDto Request)
    {
        ResultDto<ResultBrandMediaWithIdDto> Result = _brandFacad.getBrandMediaWithIdService.GetBrandMediaWithId(Request);//$"{id}.txt"; // Here, you should validate the request and the existance of the file.

        if (Result.IsSuccess)
        {
            if (System.IO.File.Exists(Result.Data.FilePath))
            {
                var fileStream = System.IO.File.OpenRead(Result.Data.FilePath);
                return File(fileStream, Result.Data.ContentType);
            }
            else
            {
                var fileStream1 = System.IO.File.OpenRead("Medias/Brand/no-image.png");
                return File(fileStream1, Result.Data.ContentType);
            }
            //return new JsonResult(
            //    new ResultDto<FileStreamResult>
            //    {
            //        IsSuccess = true,
            //        Message = "File Return Success",
            //        Data = new FileStreamResult
            //        {
            //            fileContentResult = MyFile
            //        }
            //    });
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
    [Route("GetMediaTypeForBrandMedia")]
    public ActionResult GetMediaTypeForBrandMedia()
    {
        var Result =
            _brandFacad.getMediaTypeForBrandMediaService.GetMediaTypeForBrandMedia();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("ChangeDisplayBrand")]
    public ActionResult ChangeDisplayBrand(RequestDisplayBrandDto request)
    {
        var Result =_brandFacad.displayBrandService.DisplayBrand(request);
        return new JsonResult(Result);
    }
}