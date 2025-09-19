using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.OtherSection.FacadPattern.Product.ProductModel;
using Accounting.Application.Services.OtherSection.FieldsForFilter.Queries.GetAllWithObjectName;
using Accounting.Application.Services.ProductSection.Model.Queries.GetAllValueTypeForProductModel;
using Accounting.Application.Services.ProductSection.Product.Forms;
using Accounting.Application.Services.ProductSection.ProductModel.Commands.DeleteProductModel;
using Accounting.Application.Services.ProductSection.ProductModel.Commands.DeleteProductModelMedia;
using Accounting.Application.Services.ProductSection.ProductModel.Commands.InsertNewProductModelPropertySubProperty;
using Accounting.Application.Services.ProductSection.ProductModel.Forms;
using Accounting.Application.Services.ProductSection.ProductModel.Queries.GetAllCommissionOffTabletShowForProductModel;
using Accounting.Application.Services.ProductSection.ProductModel.Queries.GetAllProductModel;
using Accounting.Application.Services.ProductSection.ProductModel.Queries.GetAllProductModelMedia;
using Accounting.Application.Services.ProductSection.ProductModel.Queries.GetAllPropertyForComboInProductModelProperties;
using Accounting.Application.Services.ProductSection.ProductModel.Queries.GetAllPropertySubPropertyForProductModel;
using Accounting.Application.Services.ProductSection.ProductModel.Queries.GetAllSubPropertyForComboInProductModelSubProperties;
using Accounting.Application.Services.ProductSection.ProductModel.Queries.GetAllValueTypeForProductModelTabletShow;
using Accounting.Application.Services.ProductSection.ProductModel.Queries.GetGenerateMainBarCodeForProductModelInsert;
using Accounting.Application.Services.ProductSection.ProductModel.Queries.GetProductModelForDetails;
using Accounting.Application.Services.ProductSection.ProductModel.Queries.GetProductModelMediaWithId;
using Accounting.Application.Services.ProductSection.ProductModel.Queries.GetProductModelThumb;
using Accounting.Application.Services.ProductSection.ProductModel.Queries.GetProductModelWithId;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Accounting.Application.Services.ProductSection.ProductModel.Queries.GetAllProductUnitForProductModel.GetAllProductUnitForProductModelService;

namespace EndPoint.Accounting.Areas.Product;

[Route("api/[controller]")]
[ApiController]
    
public class ProductModelController : ControllerBase
{
    private IProductModelFacad _ProductModelFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;

    public ProductModelController(IProductModelFacad ProductModelFacad, IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _ProductModelFacad = ProductModelFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }

    [HttpGet]
    [Route("GetAllProductFieldsForFilterSearch")]
    public ActionResult GetAllProductFieldsForFilterSearch()
    {
        RequestGetAllWithObjectNameDto request = new RequestGetAllWithObjectNameDto
        {
            ObjectName = "ProductModelsList"
        };
        ResultDto<Dictionary<string, object>> Result =
            _fieldsForFilterFacad.getAllWithObjectNameService.GetAllWithObjectName(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllValueTypeForProductModelOffCommission")]
    public ActionResult GetAllValueTypeForProductModelOffCommission()
    {
        ResultDto<List<ResultGetAllValueTypeForProductModelOffCommissionDto>> Result =
            _ProductModelFacad.getAllValueTypeForProductModelOffCommissionService.GetAllValueTypeForProductModelOffCommission();
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllValueTypeForProductModelTabletShow")]
    public ActionResult GetAllValueTypeForProductModelTabletShow()
    {
        ResultDto<List<ResultGetAllValueTypeForProductModelTabletShowDto>> Result =
            _ProductModelFacad.getAllValueTypeForProductModelTabletShowService.GetAllValueTypeForProductModelTabletShow();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllCommissionOffTabletShowForProductModel")]
    public ActionResult GetAllCommissionOffTabletShowForProductModel()
    {
        ResultDto<List<ResultGetAllCommissionOffTabletShowForProductModelDto>> Result =
            _ProductModelFacad.getAllCommissionOffTabletShowForProductModelService.GetAllCommissionOffTabletShowForProductModel();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllProductUnitForProductModel")]
    public ActionResult GetAllProductUnitForProductModel()
    {
        ResultDto<List<ResultGetAllProductUnitForProductModelDto>> Result =
            _ProductModelFacad.getAllProductUnitForProductModelService.GetAllProductUnitForProductModel();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("InsertNewProductModel")]
    public ActionResult InsertNewProductModel(NewProductModelFrm reqFrm)
    {
        var result = _ProductModelFacad.insertNewProductModelService.InsertNewProductModel(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("UpdateProductModel")]
    public ActionResult UpdateProductModel(UpdateProductModelFrm reqFrm)
    {
        var result = _ProductModelFacad.updateProductModelService.UpdateProductModel(reqFrm);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetProductModelWithId")]
    public ActionResult GetProductModelWithId(RequestGetProductModelWithIdDto reqFrm)
    {
        var result = _ProductModelFacad.getProductModelWithIdService.GetProductModelWithId(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetProductModelForDetails")]
    public ActionResult GetProductModelForDetails(RequestGetProductModelForDetailsDto reqFrm)
    {
        var result = _ProductModelFacad.getProductModelForDetailsService.GetProductModelForDetails(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetAllProductModelList")]
    [Authorize]
    public ActionResult GetAllProductModelList(RequestGetAllProductModelDto request)
    {
        request.Page = request.Page == 0 ? 1 : request.Page;
        request.PageSize = request.PageSize == 0 ? 10 : request.PageSize;
        ResultDto<List<ResultGetAllProductModelDto>> result = _ProductModelFacad.getAllProductModelService.GetAllProductModelList(request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetGenerateMainBarCodeForProductModelInsert")]
    public ActionResult GetGenerateMainBarCodeForProductModelInsert(RequestGetGenerateMainBarCodeForProductInsertDto request)
    {
        ResultDto<ResultGetGenerateMainBarCodeForProductInsertDto> result = 
            _ProductModelFacad.getGenerateMainBarCodeForProductModelInsertService.GetGenerateMainBarCodeForProductModelInsert(request);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetAllPropertyForComboInProductModelProperties")]
    public ActionResult GetAllPropertyForComboInProductModelProperties()
    {
        ResultDto<List<ResultGetAllPropertyForComboInProductModelPropertiesDto>> result =
            _ProductModelFacad.getAllPropertyForComboInProductPropertiesService.GetAllPropertyForComboInProductModelProperties();
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetAllSubPropertyForComboInProductModelSubProperties")]
    public ActionResult GetAllSubPropertyForComboInProductModelSubProperties(RequestGetAllSubPropertyForComboInProductModelSubPropertiesDto Request)
    {
        ResultDto<List<ResultGetAllSubPropertyForComboInProductModelSubPropertiesDto>> result =
            _ProductModelFacad.getAllSubPropertyForComboInProductSubPropertiesService.GetAllSubPropertyForComboInProductModelSubProperties(Request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("InsertNewProductModelPropertySubProperty")]
    public ActionResult InsertNewProductModelPropertySubProperty(RequestInsertPropertySubPropertyInProductModelDto request)
    {
        ResultDto result =
            _ProductModelFacad.insertNewProductModelPropertySubPropertyService.InsertNewProductModelPropertySubProperty(request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetAllPropertySubPropertyForProductModel")]
    public ActionResult GetAllPropertySubPropertyForProductModel(RequestGetAllPropertySubPropertyForProductModelDto request)
    {
        ResultDto<List<ResultGetAllPropertySubPropertyForProductModelDto>> result =
            _ProductModelFacad.getAllPropertySubPropertyForProductModelService.GetAllPropertySubPropertyForProductModel(request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("InsertProductModelMedia")]
    [AllowAnonymous]
    public ActionResult InsertProductModelMedia([FromForm] NewProductModelMediaFrm Request)
    {
        ResultDto Result =
            _ProductModelFacad.insertProductModelMediaService.InsertProductModelMedia(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllProductModelMedia")]
    [AllowAnonymous]
    public ActionResult GetAllProductModelMedia(RequestGetAllProductModelMediaDto Request)
    {
        ResultDto<List<ResultGetAllProductModelMediaDto>> Result =
            _ProductModelFacad.getAllProductModelMediaService.GetAllProductModelMedia(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("DeleteProductModelMedia")]
    [AllowAnonymous]
    public ActionResult DeleteProductModelMedia(RequestDeleteProductModelMediaDto Request)
    {
        ResultDto Result =
            _ProductModelFacad.deleteProductModelMediaService.DeleteProductModelMedia(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("DeleteProductModel")]
    public ActionResult DeleteProductModel(RequestDeleteProductModelDto reqFrm)
    {
        var result = _ProductModelFacad.deleteProductModelService.DeleteProductModel(reqFrm);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetMediaTypeForProductModelMedia")]
    public ActionResult GetMediaTypeForProductModelMedia()
    {
        var Result =
            _ProductModelFacad.getMediaTypeForProductModelMediaService.GetMediaTypeForProductModelMedia();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetProductModelMediaWithId")]
    [AllowAnonymous]
    public ActionResult GetProductModelMediaWithId(RequestProductModelMediaWithIdDto Request)
    {
        ResultDto<ResultProductModelMediaWithIdDto> Result = _ProductModelFacad.getProductModelMediaWithIdService.GetProductModelMediaWithId(Request);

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
    [Route("GetProductModelThumb")]
    public ActionResult GetProductModelThumb(RequestGetProductModelThumbDto Request)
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
            fileStream = System.IO.File.OpenRead("Medias/ProductModel/thumb/no-image.png");
            return File(fileStream, "image/jpeg");
        }
    }

    [HttpGet(nameof(ComboBoxSearch))]
    public IActionResult ComboBoxSearch(string s)
    {
        return Ok("hello");
    }
}