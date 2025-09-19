using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.OtherSection.FacadPattern.Product.Category;
using Accounting.Application.Services.OtherSection.FieldsForFilter.Queries.GetAllWithObjectName;
using Accounting.Application.Services.ProductSection.Category.Commands.DeleteCategory;
using Accounting.Application.Services.ProductSection.Category.Commands.DeleteCategoryMedia;
using Accounting.Application.Services.ProductSection.Category.Commands.UpdateActiveDeActiveCategory;
using Accounting.Application.Services.ProductSection.Category.Forms;
using Accounting.Application.Services.ProductSection.Category.Forms.InsertNewCategory;
using Accounting.Application.Services.ProductSection.Category.Forms.UpdateCategory;
using Accounting.Application.Services.ProductSection.Category.Forms.UpdateCategoryParent;
using Accounting.Application.Services.ProductSection.Category.Queries.GetAllCategory;
using Accounting.Application.Services.ProductSection.Category.Queries.GetAllCategoryMedia;
using Accounting.Application.Services.ProductSection.Category.Queries.GetCategoryForDetails;
using Accounting.Application.Services.ProductSection.Category.Queries.GetCategoryMediaWithId;
using Accounting.Application.Services.ProductSection.Category.Queries.GetCategoryThumb;
using Accounting.Application.Services.ProductSection.Category.Queries.GetCategoryWithId;
using Accounting.Application.Services.ProductSection.Category.Queries.GetGenerateCodeForCategoryInsert;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Accounting.Application.Services.ProductSection.Category.Queries.GetAllCategoryForCombo;
using Accounting.Application.Services.ProductSection.Category.Commands.ArrangementAllCategoryCode;

namespace EndPoint.Accounting.Areas.Product;

[Route("api/[controller]")]
[ApiController]
    
public class CategoryController : ControllerBase
{
    private ICategoryFacad _CategoryFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;

    public CategoryController(ICategoryFacad CategoryFacad, IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _CategoryFacad = CategoryFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }
    [HttpGet]
    [Route("GetAllCategoryFieldsForFilterSearch")]
    public ActionResult GetAllCategoryFieldsForFilterSearch()
    {
        RequestGetAllWithObjectNameDto request = new RequestGetAllWithObjectNameDto
        {
            ObjectName = "CategoryList"
        };
        ResultDto<Dictionary<string, object>> Result =
            _fieldsForFilterFacad.getAllWithObjectNameService.GetAllWithObjectName(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("InsertNewCategory")]
    public ActionResult InsertNewCategory(NewCategoryFrm reqFrm)
    {
        var result = _CategoryFacad.insertNewCategoryService.InsertNewCategory(reqFrm);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("UpdateCategory")]
    public ActionResult UpdateCategory(UpdateCategoryFrm reqFrm)
    {
        var result = _CategoryFacad.updateCategoryService.UpdateCategory(reqFrm);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("UpdateCategoryParent")]
    public ActionResult UpdateCategoryParent(UpdateCategoryParentFrm reqFrm)
    {
        var result = _CategoryFacad.updateCategoryParentService.UpdateCategoryParent(reqFrm);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("UpdateActiveDeActiveCategory")]
    public ActionResult UpdateActiveDeActiveCategory(UpdateActiveDeActiveCategoryFrm reqFrm)
    {
        var result = _CategoryFacad.updateActiveDeActiveCategoryService.UpdateActiveDeActiveCategory(reqFrm);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("DeleteCategory")]
    public ActionResult DeleteCategory(RequestDeleteCategoryDto reqFrm)
    {
        var result = _CategoryFacad.deleteCategoryService.DeleteCategory(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetAllCategory")]
    public ActionResult GetAllCategory(RequestGetAllCategoryDto Request)
    {
        ResultDto<List<ResultGetAllCategoryDto>> result = _CategoryFacad.getAllCategoryService.GetAllCategory(Request);
        return new JsonResult(result);
    }
    [HttpGet]
    [Route("GetAllCategoryForCombo")]
    public ActionResult GetAllCategoryForCombo()
    {
        ResultDto<List<ResultGetAllCategoryForComboDto>> result =
            _CategoryFacad.getAllCategoryForComboService.GetAllCategoryForCombo();
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetCategoryThumb")]
    public ActionResult GetCategoryThumb(RequestGetCategoryThumbDto Request)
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
            fileStream = System.IO.File.OpenRead("Medias/Category/thumb/no-image.png");
            return File(fileStream, "image/jpeg");
        }
    }

    [HttpPost]
    [Route("GetGenerateCodeForCategoryInsert")]
    public ActionResult GetGenerateCodeForCategoryInsert(RequestGetGenerateCodeForCategoryInsertDto request)
    {
        ResultDto<ResultGetGenerateCodeForCategoryInsertDto> result = _CategoryFacad.getGenerateCodeForCategoryInsertService.GetGenerateCodeForCategoryInsert(request);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetCategoryForDetails")]
    public ActionResult GetCategoryForDetails(RequestCategoryForDetailsDto Request)
    {
        ResultDto<ResultCategoryForDetailsDto> Result = _CategoryFacad.getCategoryForDetailsService.GetCategoryForDetails(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetCategoryWithId")]
    public ActionResult GetCategoryWithId(RequestCategoryWithIdDto Request)
    {
        ResultDto<ResultGetCategoryWithIdDto> Result =
            _CategoryFacad.getCategoryWithIdService.GetCategoryWithId(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("InsertCategoryMedia")]
    [AllowAnonymous]
    public ActionResult InsertCategoryMedia([FromForm] NewCategoryMediaFrm Request)
    {
        ResultDto Result =
            _CategoryFacad.insertCategoryMediaService.InsertCategoryMedia(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllCategoryMedia")]
    [AllowAnonymous]
    public ActionResult GetAllCategoryMedia(RequestGetAllCategoryMediaDto Request)
    {
        ResultDto<List<ResultGetAllCategoryMediaDto>> Result =
            _CategoryFacad.getAllCategoryMediaService.GetAllCategoryMedia(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("DeleteCategoryMedia")]
    [AllowAnonymous]
    public ActionResult DeleteCategoryMedia(RequestDeleteCategoryMediaDto Request)
    {
        ResultDto Result =
            _CategoryFacad.deleteCategoryMediaService.DeleteCategoryMedia(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetMediaTypeForCategoryMedia")]
    public ActionResult GetMediaTypeForCategoryMedia()
    {
        var Result =
            _CategoryFacad.getMediaTypeForCategoryMediaService.GetMediaTypeForCategoryMedia();
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("ArrangementAllCategoryCode")]
    public ActionResult ArrangementAllCategoryCode(ArrangementAllCategoryCodeDto Request)
    {
        var Result = _CategoryFacad.arrangementAllCategoryCodeService.ArrangementAllCategoryCode(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetCategoryMediaWithId")]
    [AllowAnonymous]
    public ActionResult GetCategoryMediaWithId(RequestCategoryMediaWithIdDto Request)
    {
        ResultDto<ResultCategoryMediaWithIdDto> Result = _CategoryFacad.getCategoryMediaWithIdService.GetCategoryMediaWithId(Request);//$"{id}.txt"; // Here, you should validate the request and the existance of the file.

        if (Result.IsSuccess)
        {
            if (System.IO.File.Exists(Result.Data.FilePath))
            {
                var fileStream = System.IO.File.OpenRead(Result.Data.FilePath);
                return File(fileStream, Result.Data.ContentType);
            }
            else
            {
                var fileStream1 = System.IO.File.OpenRead("Medias/Category/no-image.png");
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
}