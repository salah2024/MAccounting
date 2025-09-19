using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Commands.ChangeConfirmCustomerPlaceInfo;
using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Commands.CustomerPlaceMedia;
using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Commands.DeleteCustomerPlaceInfo;
using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Commands.DeleteCustomerPlaceMedia;
using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Commands.InsertCustomerPlaceInfo;
using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Forms;
using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Queries.GetAllCustomerPlaceInfo;
using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Queries.GetAllCustomerPlaceInfoClass;
using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Queries.GetAllCustomerPlaceMedia;
using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Queries.GetCustomerPlaceInfoWithId;
using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Queries.GetCustomerPlaceMediaWithId;
using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Queries.GetOwnershipTypeForCustomerPlace;
using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Queries.ViewCustomerPlaceInfoDetails;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.UserManagement.Controller;

[Route("api/[controller]")]
[ApiController]
    
public class CustomerPlaceInfoController : ControllerBase
{
    private readonly ICustomerPlaceInfoFacad _customerPlaceFacad;
    public CustomerPlaceInfoController(ICustomerPlaceInfoFacad customerPlaceFacad)
    {
        _customerPlaceFacad = customerPlaceFacad;
    }

    [HttpPost]
    [Route("GetAllCustomerPlaceInfo")]
    public ActionResult GetAllCustomerPlaceInfo(RequestGetAllCustomerPlaceInfoDto Request)
    {
        Request.Page = Request.Page == 0 ? 1 : Request.Page;
        Request.PageSize = Request.PageSize == 0 ? 10 : Request.PageSize;

        ResultDto<List<ResultGetAllCustomerPlaceInfoDto>> Result = _customerPlaceFacad.getAllCustomerPlaceInfoService.GetAllCustomerPlace(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetCustomerPlaceInfoWithId")]
    public ActionResult GetCustomerPlaceInfoWithId(RequestCustomerPlaceInfoDto Request)
    {
        ResultDto<ResultCustomerPlaceInfoDto> Result =
            _customerPlaceFacad.getCustomerPlaceInfoWithIdService.GetCustomerPlaceInfoWithId(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("AddNewCustomerPlaceInfo")]
    public ActionResult AddNewCustomerPlaceInfo(NewCustomerPlaceInfoFrm Request)
    {
        ResultDto<ResultInsertCustomerPlaceInfoDto> Result = _customerPlaceFacad.insertCustomerPlaceInfoService.InsertCustomerPlaceInfo(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("UpdateCustomerPlaceInfo")]
    public ActionResult UpdateCustomerPlaceInfo(UpdateCustomerPlaceInfoFrm Request)
    {
        ResultDto Result = _customerPlaceFacad.updateCustomerPlaceInfoService.UpdateCustomerPlaceInfo(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("DeleteCustomerPlaceInfo")]
    public ActionResult DeleteCustomerPlaceInfo(RequestDeleteCustomerPlaceInfoDto Request)
    {
        ResultDto Result = _customerPlaceFacad.deleteCustomerPlaceInfoService.DeleteCustomerPlaceInfo(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("ViewCustomerPlaceInfoDetails")]
    public ActionResult ViewCustomerPlaceInfoDetails(RequestCustomerPlaceInfoForDetailsDto Request)
    {
        ResultDto<ResultCustomerPlaceInfoForDetailsDto> Result = _customerPlaceFacad.viewCustomerPlaceInfoDetailsService.ViewCustomerPlaceInfoDetails(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("InsertCustomerPlaceMedia")]
    [AllowAnonymous]
    public ActionResult InsertCustomerPlaceMedia([FromForm] NewCustomerPlaceMediaFrm Request)
    {
        ResultDto Result =
            _customerPlaceFacad.insertCustomerPlaceMediaService.InsertCustomerPlaceMedia(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllCustomerPlaceMedia")]
    [AllowAnonymous]
    public ActionResult GetAllCustomerPlaceMedia(RequestGetAllCustomerPlaceMediaDto Request)
    {
        ResultDto<List<ResultGetAllCustomerPlaceMediaDto>> Result =
            _customerPlaceFacad.getAllCustomerPlaceMediaService.GetAllCustomerPlaceMedia(Request);
        return new JsonResult(Result);
    }
        
    [HttpPost]
    [Route("GetOwnershipTypeForCustomerPlace")]
    public ActionResult GetOwnershipTypeForCustomerPlace()
    {
        ResultDto<List<ResultOwnershipTypeForCustomerPlaceDto>> Result =
            _customerPlaceFacad.getOwnershipTypeForCustomerPlaceService.GetOwnershipTypeForCustomerPlace();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("DeleteCustomerPlaceMedia")]
    [AllowAnonymous]
    public ActionResult DeleteCustomerPlaceMedia(RequestDeleteCustomerPlaceMediaDto Request)
    {
        ResultDto Result =
            _customerPlaceFacad.deleteCustomerPlaceMediaService.DeleteCustomerPlaceMedia(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetMediaTypeForCustomerPlaceMedia")]
    public ActionResult GetMediaTypeForCustomerPlaceMedia()
    {
        var Result =
            _customerPlaceFacad.getMediaTypeForCustomerPlaceMediaService.GetMediaTypeForCustomerPlaceMedia();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetCustomerPlaceMediaWithId")]
    [AllowAnonymous]
    public ActionResult GetCustomerPlaceMediaWithId(RequestCustomerPlaceMediaWithIdDto Request)
    {
        ResultDto<ResultCustomerPlaceMediaWithIdDto> Result = _customerPlaceFacad.getCustomerPlaceMediaWithIdService.GetCustomerPlaceMediaWithId(Request);
        if (Result.IsSuccess)
        {
            if (System.IO.File.Exists(Result.Data.FilePath))
            {
                var fileStream = System.IO.File.OpenRead(Result.Data.FilePath);
                return File(fileStream, Result.Data.ContentType);
            }
            else
            {
                var fileStream1 = System.IO.File.OpenRead("Medias/CustomerPlace/no-image.png");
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
    [Route("GetCustomerPlaceThumb")]
    public ActionResult GetCustomerPlaceThumb(RequestCustomerPlaceMediaWithIdDto Request)
    {
        ResultDto<ResultCustomerPlaceMediaWithIdDto> Result = _customerPlaceFacad.getCustomerPlaceMediaWithIdService.GetCustomerPlaceMediaWithId(Request);
        if (Result.IsSuccess)
        {
            var fileStream = System.IO.File.OpenRead(Result.Data.FilePath);
            if (System.IO.File.Exists(Result.Data.FilePath))
                return File(fileStream, Result.Data.ContentType);
            else
            {
                var fileStream1 = System.IO.File.OpenRead("Medias/CustomerPlace/thumb/no-image.png");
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

    [HttpGet]
    [Route("GetAllCustomerPlaceInfoClass")]
    public async Task<ActionResult> GetAllCustomerPlaceInfoClass()
    {
        ResultDto<List<ResultGetAllCustomerPlaceInfoClassDto>> Result = await 
            _customerPlaceFacad.getAllCustomerPlaceInfoClassService.GetAllCustomerPlaceInfoClass();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("ChangeConfirmCustomerPlaceInfo")]
    public async Task<ActionResult> ChangeConfirmCustomerPlaceInfo(RequestChangeConfirmCustomerPlaceInfoDto request)
    {
        ResultDto Result = await _customerPlaceFacad.changeConfirmCustomerPlaceInfoService.ChangeConfirmCustomerPlaceInfo(request);
        return new JsonResult(Result);
    }
}