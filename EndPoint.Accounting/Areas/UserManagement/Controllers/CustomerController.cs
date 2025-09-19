using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Services.CustomerSection.Customer.Queries.GetAllCustomers;
using Accounting.Application.Services.OtherSection.FieldsForFilter.Queries.GetAllWithObjectName;
using Accounting.Application.Services.UserSection.CreditLimitForCustomer.Queries.GetCreditLimitForCustomerActive;
using Accounting.Application.Services.UserSection.Customer.Commands.ConfirmCustomer;
using Accounting.Application.Services.UserSection.Customer.Commands.DeleteCustomer;
using Accounting.Application.Services.UserSection.Customer.Commands.DeleteCustomerMedia;
using Accounting.Application.Services.UserSection.Customer.Commands.DeleteMultipleCustomerByAdmin;
using Accounting.Application.Services.UserSection.Customer.Commands.InsertCustomer;
using Accounting.Application.Services.UserSection.Customer.Commands.InsertCustomerGuilds;
using Accounting.Application.Services.UserSection.Customer.Commands.InsertCustomerInGroup;
using Accounting.Application.Services.UserSection.Customer.Commands.InsertCustomerMedia;
using Accounting.Application.Services.UserSection.Customer.Forms;
using Accounting.Application.Services.UserSection.Customer.Queries.GetAllCustomerMedia;
using Accounting.Application.Services.UserSection.Customer.Queries.GetAllGuildsForCustomer;
using Accounting.Application.Services.UserSection.Customer.Queries.GetAllLanguageForCustomerInsert;
using Accounting.Application.Services.UserSection.Customer.Queries.GetAllUserGroupForCustomer;
using Accounting.Application.Services.UserSection.Customer.Queries.GetCountryForCustomerInsert;
using Accounting.Application.Services.UserSection.Customer.Queries.GetCustomerGroups;
using Accounting.Application.Services.UserSection.Customer.Queries.GetCustomerGuilds;
using Accounting.Application.Services.UserSection.Customer.Queries.GetCustomerMediaWithId;
using Accounting.Application.Services.UserSection.Customer.Queries.GetCustomerThumb;
using Accounting.Application.Services.UserSection.Customer.Queries.GetCustomerWithFullNameOrMobileForSiteApp;
using Accounting.Application.Services.UserSection.Customer.Queries.GetCustomerWithId;
using Accounting.Application.Services.UserSection.Customer.Queries.GetSocialNumberTypeForUpdateCustomer;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.UserManagement.Controllers;

[Route("api/[controller]")]
[ApiController]

public class CustomerController : ControllerBase
{
    private readonly ICustomerFacad _customerFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;
    public CustomerController(ICustomerFacad customerFacad,
        IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _customerFacad = customerFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }
    [HttpGet]
    [Route("GetAllCustomersFieldsForFilterSearch")]
    public ActionResult GetAllCustomersFieldsForFilterSearch()
    {
        RequestGetAllWithObjectNameDto request = new RequestGetAllWithObjectNameDto
        {
            ObjectName = "CustomersList"
        };
        ResultDto<Dictionary<string, object>> Result =
            _fieldsForFilterFacad.getAllWithObjectNameService.GetAllWithObjectName(request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllCustomers")]
    public ActionResult GetAllCustomers(RequestGetAllCustomersDto Request)
    {
        //var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        //var resultGetTokenDto = ApiToken.GetDataFromToken(token);

        Request.Page = Request.Page == 0 ? 1 : Request.Page;
        Request.PageSize = Request.PageSize == 0 ? 10 : Request.PageSize;
        ResultDto<List<ResultAllCustomersDto>> Result =
            _customerFacad.getAllCustomerService.GetAllCustomer(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("InsertNewCustomer")]
    public ActionResult InsertNewCustomer(CustomerInsertFrm Request)
    {
        ResultWithValidationDto<ResultInsertCustomerDto> Result = _customerFacad.InsertCustomerService.InsertCustomer(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("InsertCustomerGuilds")]
    public ActionResult InsertCustomerGuilds(RequestCustomerGuildListForInsertDto Request)
    {
        ResultDto Result = _customerFacad.insertCustomerGuildsService.InsertCustomerGuild(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetCountryForCustomerInsert")]
    public ActionResult GetCountryForCustomerInsert()
    {
        ResultDto<List<ResultAllCountryForCustomerInsertDto>> Result =
            _customerFacad.getCountryForCustomerInsertService.GetCountryForCustomerInsert();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllLanguageForCustomerInsert")]
    public ActionResult GetAllLanguageForCustomerInsert()
    {
        ResultDto<List<ResultGetAllLanguageForCustomerDto>> Result =
            _customerFacad.getAllLanguageForCustomerInsertService.GetAllLanguageForCustomerInsert();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetCustomerWithId")]
    public ActionResult GetCustomerWithId(RequestGetCustomerWithIdDto Request)
    {
        ResultDto<ResultGetCustomerWithIdDto> Result =
            _customerFacad.getCustomerWithIdService.GetCustomerWithId(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("UpdateCustomer")]
    public ActionResult UpdateCustomer(CustomerUpdateFrm Request)
    {
        ResultDto Result = _customerFacad.updateCustomerService.UpdateCustomer(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("DeleteCustomer")]
    public async Task<ActionResult> DeleteCustomer(RequestDeleteCustomerDto Request)
    {
        ResultDto Result = await _customerFacad.deleteCustomerService.DeleteCustomer(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("ConfirmCustomer")]
    public async Task<ActionResult> ConfirmCustomer(RequestConfirmCustomerDto Request)
    {
        ResultDto Result = await _customerFacad.confirmCustomerService.ConfirmCustomerAsync(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetCustomerGuilds")]
    public ActionResult GetCustomerGuilds(RequestCustomerGuildsDto Request)
    {
        ResultDto<List<ResultCustomerGuildsDto>> Result = _customerFacad.getCustomerGuildsService.GetCustomerGuilds(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetCustomerGroups")]
    public ActionResult GetCustomerGroups(RequestCustomerGroupsDto Request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto<List<ResultCustomerGroupsDto>> Result = _customerFacad.getCustomerGroupsService.GetCustomerGroups(Request, resultGetTokenDto);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("InsertCustomerInGroup")]
    public ActionResult InsertCustomerInGroup(RequestInsertCustomerInGroupDto Request)
    {
        ResultDto Result = _customerFacad.insertCustomerInGroupService.InsertCustomerInGroup(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("InsertNewCreditLimitForCustomer")]
    public ActionResult InsertNewCreditLimitForCustomer(CreditLimitForCustomerFrm Request)
    {
        ResultDto Result = _customerFacad.insertNewCreditLimitForCustomerService.InsertNewCreditLimitForCustomer(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetCreditLimitForCustomerActive")]
    public ActionResult GetCreditLimitForCustomerActive(RequestCreditLimitForCustomerActiveDto Request)
    {
        ResultDto<List<ResultCreditLimitForCustomerActiveDto>> Result = _customerFacad.getCreditLimitForCustomerActiveService.GetCreditLimitForCustomerActive(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllGuildsForCustomer")]
    public ActionResult GetAllGuildsForCustomer()
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto<List<ResultAllGuildsForCustomerDto>> Result = _customerFacad.getAllGuildsForCustomerService.GetAllGuildsForCustomer(resultGetTokenDto);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllUserGroupsForCustomer")]
    public ActionResult GetAllUserGroupsForCustomer()
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto<List<ResultGetAllUserGroupForCustomerDto>> Result = _customerFacad.getAllUserGroupForCustomerService.GetAllUserGroupForCustomer(resultGetTokenDto);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetSocialNumberTypeForUpdateCustomer")]
    public ActionResult GetSocialNumberTypeForUpdateCustomer()
    {
        ResultDto<List<ResultGetSocialNumberTypeForUpdateCustomerDto>> Result =
            _customerFacad.getSocialNumberTypeForUpdateCustomerService.GetSocialNumberTypeForUpdateCustomer();
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("ActiveDeActiveCustomer")]
    public ActionResult ActiveDeActiveCustomer(ActiveDeActiveCustomerFrm request)
    {
        ResultDto Result = _customerFacad.activeDeActiveCustomerService.ActiveDeActiveCustomer(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("InsertCustomerMedia")]
    [AllowAnonymous]
    public ActionResult InsertCustomerMedia([FromForm] NewCustomerMediaFrm Request)
    {
        ResultDto Result =
            _customerFacad.insertCustomerMediaService.InsertCustomerMedia(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllCustomerMedia")]
    [AllowAnonymous]
    public ActionResult GetAllCustomerMedia(RequestGetAllCustomerMediaDto Request)
    {
        ResultDto<List<ResultGetAllCustomerMediaDto>> Result =
            _customerFacad.getAllCustomerMediaService.GetAllCustomerMedia(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("DeleteCustomerMedia")]
    [AllowAnonymous]
    public ActionResult DeleteCustomerMedia(RequestDeleteCustomerMediaDto Request)
    {
        ResultDto Result =
            _customerFacad.deleteCustomerMediaService.DeleteCustomerMedia(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetMediaTypeForCustomerMedia")]
    public ActionResult GetMediaTypeForCustomerMedia()
    {
        var Result =
            _customerFacad.getMediaTypeForCustomerMediaService.GetMediaTypeForCustomerMedia();
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetCustomerMediaWithId")]
    [AllowAnonymous]
    public ActionResult GetCustomerMediaWithId(RequestCustomerMediaWithIdDto Request)
    {
        ResultDto<ResultCustomerMediaWithIdDto> Result = _customerFacad.getCustomerMediaWithIdService.GetCustomerMediaWithId(Request);//$"{id}.txt"; // Here, you should validate the request and the existance of the file.

        if (Result.IsSuccess)
        {
            if (System.IO.File.Exists(Result.Data.FilePath))
            {
                var fileStream = System.IO.File.OpenRead(Result.Data.FilePath);
                return File(fileStream, Result.Data.ContentType);
            }
            else
            {
                var fileStream1 = System.IO.File.OpenRead("Medias/User/no-image.png");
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
    [Route("GetCustomerThumb")]
    public ActionResult GetCustomerThumb(RequestGetCustomerThumbDto Request)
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
            fileStream = System.IO.File.OpenRead("Medias/User/thumb/no-image.png");
            return File(fileStream, "image/jpeg");
        }
    }
    [HttpPost]
    [Route("GetCustomerWithFullNameOrMobile")]
    public ActionResult GetCustomerWithFullNameOrMobile(RequestGetCustomerWithFullNameOrMobileForSiteAppDto request)
    {
        var Result = _customerFacad.getCustomerWithFullNameOrMobileForSiteAppService
            .GetCustomerWithFullNameOrMobileForSiteApp(request);
        return new JsonResult(Result);
    }
    [HttpGet]
    [Route("GetAllPostTypeForCustomer")]
    public async Task<ActionResult> GetAllPostTypeForCustomer()
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        var Result = await _customerFacad.getAllPostForCustomerService.GetAllPostForCustomer(resultGetTokenDto);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("DeleteMultipleCustomers")]
    public async Task<ActionResult> DeleteMultipleCustomers(List<RequestDeleteMultipleCustomerByAdminDto> request)
    {
        var Result = await _customerFacad.deleteMultipleCustomerByAdminService.DeleteMultipleCustomerByAdmin(request);
        return new JsonResult(Result);
    }

}