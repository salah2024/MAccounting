using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.OtherSection.FacadPattern.Product.Product;
using Accounting.Application.Services.OtherSection.FieldsForFilter.Queries.GetAllWithObjectName;
using Accounting.Application.Services.ProductSection.Category.Queries.GetAllCategory;
using Accounting.Application.Services.ProductSection.Product.Commands.ActiveDeActiveProduct;
using Accounting.Application.Services.ProductSection.Product.Commands.DeleteProduct;
using Accounting.Application.Services.ProductSection.Product.Commands.DeleteProductMedia;
using Accounting.Application.Services.ProductSection.Product.Forms;
using Accounting.Application.Services.ProductSection.Product.Queries.GetAllProduct;
using Accounting.Application.Services.ProductSection.Product.Queries.GetAllProductMedia;
using Accounting.Application.Services.ProductSection.Product.Queries.GetCategoryForComboInProduct;
using Accounting.Application.Services.ProductSection.Product.Queries.GetGenerateCodeForProductInsert;
using Accounting.Application.Services.ProductSection.Product.Queries.GetProductForDetails;
using Accounting.Application.Services.ProductSection.Product.Queries.GetProductMediaWithId;
using Accounting.Application.Services.ProductSection.Product.Queries.GetProductThumb;
using Accounting.Application.Services.ProductSection.Product.Queries.GetProductWithId;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Product;

[Route("api/[controller]")]
[ApiController]

public class ProductsController : ControllerBase
{
    private IProductFacad _ProductFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;

    public ProductsController(IProductFacad ProductFacad, IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _ProductFacad = ProductFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }
    [HttpGet]
    [Route("GetAllProductFieldsForFilterSearch")]
    public ActionResult GetAllProductFieldsForFilterSearch()
    {
        RequestGetAllWithObjectNameDto request = new RequestGetAllWithObjectNameDto
        {
            ObjectName = "ProductsList"
        };
        ResultDto<Dictionary<string, object>> Result =
            _fieldsForFilterFacad.getAllWithObjectNameService.GetAllWithObjectName(request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetGenerateCodeForProductInsert")]
    public ActionResult GetGenerateCodeForProductInsert(RequestGetGenerateCodeForProductInsertDto request)
    {
        ResultDto<ResultGetGenerateCodeForProductInsertDto> Result =
            _ProductFacad.getGenerateCodeForProductInsertService.GetGenerateCodeForProductInsert(request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllProductList")]
    public ActionResult GetAllProductList(RequestGetAllProductDto request)
    {
        request.Page = request.Page == 0 ? 1 : request.Page;
        request.PageSize = request.PageSize == 0 ? 10 : request.PageSize;
        ResultDto<List<ResultGetAllProductDto>> Result =
            _ProductFacad.getAllProductService.GetAllProductList(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetCategoryForComboInProduct")]
    [Authorize]
    public ActionResult GetCategoryForComboInProduct()//RequestGetCategoryForComboInProductDto Request)
    {
        ResultDto<List<ResultGetCategoryForComboInProductDto>> Result =
            _ProductFacad.getCategoryForComboInProductService.GetCategoryForComboInProduct();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetProductWithId")]
    public ActionResult GetProductWithId(RequestGetProductWithIdDto request)
    {
        ResultDto<ResultGetProductWithIdDto> Result =
            _ProductFacad.getProductWithIdService.GetProductWithId(request);
        return new JsonResult(Result);
    }


    [HttpPost]
    [Route("InsertNewProduct")]
    public async Task<ActionResult> InsertNewProduct(NewProductFrm reqFrm)
    {
        var result = await _ProductFacad.insertNewProductService.InsertNewProduct(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("UpdateProduct")]
    public async Task<ActionResult> UpdateProductAsync(UpdateProductFrm reqFrm)
    {
        var result = await _ProductFacad.updateProductService.ExecuteAsync(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("ActiveDeActiveProduct")]
    public ActionResult ActiveDeActiveProduct(ActiveDeActiveProductDto reqFrm)
    {
        var result = _ProductFacad.activeDeActiveProductService.ActiveDeActiveProduct(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetProductForDetails")]
    public ActionResult GetProductForDetails(RequestGetProductForDetailsDto reqFrm)
    {
        ResultDto<ResultGetProductForDetailsDto> result = _ProductFacad.getProductForDetailsService.GetProductForDetails(reqFrm);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("InsertProductMedia")]
    [AllowAnonymous]
    public ActionResult InsertProductMedia([FromForm] NewProductMediaFrm Request)
    {
        ResultDto Result =
            _ProductFacad.insertProductMediaService.InsertProductMedia(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllProductMedia")]
    [AllowAnonymous]
    public ActionResult GetAllProductMedia(RequestGetAllProductMediaDto Request)
    {
        ResultDto<List<ResultGetAllProductMediaDto>> Result =
            _ProductFacad.getAllProductMediaService.GetAllProductMedia(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("DeleteProductMedia")]
    [AllowAnonymous]
    public ActionResult DeleteProductMedia(RequestDeleteProductMediaDto Request)
    {
        ResultDto Result =
            _ProductFacad.deleteProductMediaService.DeleteProductMedia(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("DeleteProduct")]
    public async Task<ActionResult> DeleteProduct(RequestDeleteProductDto request)
    {
        var result = await _ProductFacad.deleteProductService.DeleteProduct(request);
        return Ok(result);
    }

    [HttpPost]
    [Route("GetMediaTypeForProductMedia")]
    public ActionResult GetMediaTypeForProductMedia()
    {
        var Result =
            _ProductFacad.getMediaTypeForProductMediaService.GetMediaTypeForProductMedia();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetProductMediaWithId")]
    [AllowAnonymous]
    public ActionResult GetCategoryMediaWithId(RequestProductMediaWithIdDto Request)
    {
        ResultDto<ResultProductMediaWithIdDto> Result = _ProductFacad.getProductMediaWithIdService.GetProductMediaWithId(Request);

        if (Result.IsSuccess)
        {
            if (System.IO.File.Exists(Result.Data.FilePath))
            {
                var fileStream = System.IO.File.OpenRead(Result.Data.FilePath);
                return File(fileStream, Result.Data.ContentType);
            }
            else
            {
                var fileStream1 = System.IO.File.OpenRead("Medias/Product/no-image.png");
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
    [Route("GetProductThumb")]
    public ActionResult GetProductThumb(RequestGetProductThumbDto Request)
    {
        FileStream fileStream = null;
        if (Request.FileName != null)
        {
            if (System.IO.File.Exists(Request.FilePath + "/thumb/" + Request.FileName))
                fileStream = System.IO.File.OpenRead(Request.FilePath + "/thumb/" + Request.FileName);
            else
                fileStream = System.IO.File.OpenRead(Request.FilePath + "/thumb/no-image.png");
            return File(fileStream, Request.ContentType);
        }
        else
        {
            fileStream = System.IO.File.OpenRead("Medias/Product/thumb/no-image.png");
            return File(fileStream, "image/jpeg");
        }
    }

    [HttpPost]
    [Route("GetBrandsForProductInsert")]
    public ActionResult GetBrandsForProductInsert()
    {
        var Result =
            _ProductFacad.getBrandsForProductInsertService.GetBrandsForProductInsert();
        return new JsonResult(Result);
    }
}