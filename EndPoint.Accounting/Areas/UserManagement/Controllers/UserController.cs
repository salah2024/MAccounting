using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Services.OtherSection.FieldsForFilter.Queries.GetAllWithObjectName;
using Accounting.Application.Services.UserSection.User.Commands.DeleteMultipleUsersByAdmin;
using Accounting.Application.Services.UserSection.User.Commands.DeleteUserByAdmin;
using Accounting.Application.Services.UserSection.User.Commands.DeleteUserMedia;
using Accounting.Application.Services.UserSection.User.Commands.InsertUser;
using Accounting.Application.Services.UserSection.User.Commands.InsertUserInfoUserGroup;
using Accounting.Application.Services.UserSection.User.Commands.InsertUserMedia;
using Accounting.Application.Services.UserSection.User.Commands.InsertUserRole;
using Accounting.Application.Services.UserSection.User.Commands.RegisterUserAdminMoreInfo;
using Accounting.Application.Services.UserSection.User.Commands.UpdateCurrentLanguage;
using Accounting.Application.Services.UserSection.User.Forms;
using Accounting.Application.Services.UserSection.User.Forms.RegisterUserByAdminMobile;
using Accounting.Application.Services.UserSection.User.Queries.CheckUserRegisterStepNum;
using Accounting.Application.Services.UserSection.User.Queries.GetAllLanguageForUserInsert;
using Accounting.Application.Services.UserSection.User.Queries.GetAllRolesForUser;
using Accounting.Application.Services.UserSection.User.Queries.GetAllUserGroupForUser;
using Accounting.Application.Services.UserSection.User.Queries.GetAllUserInfo;
using Accounting.Application.Services.UserSection.User.Queries.GetAllUserMedia;
using Accounting.Application.Services.UserSection.User.Queries.GetAllUsersWithRoles;
using Accounting.Application.Services.UserSection.User.Queries.GetCountryForUserInsert;
using Accounting.Application.Services.UserSection.User.Queries.GetCurrentLanguage;
using Accounting.Application.Services.UserSection.User.Queries.GetDistributorsInDictionary;
using Accounting.Application.Services.UserSection.User.Queries.GetDriversInDictionary;
using Accounting.Application.Services.UserSection.User.Queries.GetSocialNumberTypeForUpdateUser;
using Accounting.Application.Services.UserSection.User.Queries.GetUserAllDetails;
using Accounting.Application.Services.UserSection.User.Queries.GetUserInfoGuilds;
using Accounting.Application.Services.UserSection.User.Queries.GetUserInfoRoles;
using Accounting.Application.Services.UserSection.User.Queries.GetUserInfoUserGroups;
using Accounting.Application.Services.UserSection.User.Queries.GetUserMediaWithId;
using Accounting.Application.Services.UserSection.User.Queries.GetUserThumb;
using Accounting.Application.Services.UserSection.User.Queries.GetUserWithId;
using Accounting.Application.Services.UserSection.User.Queries.GetWorkFollowForUser;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.UserManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
[Area("کاربران")]

public class UserController : ControllerBase
{
    private readonly IUserFacad _userFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;
    private IDataBaseContext _context;

    public UserController(IUserFacad userFacad, IFieldsForFilterFacad fieldsForFilterFacad, IDataBaseContext context)
    {
        _userFacad = userFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
        _context = context;
    }
    [HttpGet]
    [Route("GetAllUsersFieldsForFilterSearch")]
    public ActionResult GetAllUsersFieldsForFilterSearch()
    {
        RequestGetAllWithObjectNameDto request = new RequestGetAllWithObjectNameDto
        {
            ObjectName = "UsersList"
        };
        ResultDto<Dictionary<string, object>> Result =
            _fieldsForFilterFacad.getAllWithObjectNameService.GetAllWithObjectName(request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllUsers")]
    public ActionResult GetAllUsers(RequestGetAllUsersWithRolesDto Request)
    {
        //ParameterForFilteSearchDto parameter = new ParameterForFilteSearchDto
        //{
        //    Parameters = "All,FullName",
        //    SearchValue = "saman",
        //};
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        Request.Page = Request.Page == 0 ? 1 : Request.Page;
        Request.PageSize = Request.PageSize == 0 ? 10 : Request.PageSize;
        ResultDto<List<ResultAllUsersDto>> Result =
            _userFacad.getAllUserWithRolesService.GetAllUserWithRoles(Request);
        return new JsonResult(Result);
    }

    //[HttpGet]
    //[Route("GetAllUsersInfo")]
    //public List<ResultGetAllUserInfoDto> GetAllUsersInfo()
    //{
    //    List<ResultGetAllUserInfoDto> Result =
    //        _userFacad.getAllUserInfoService.GetAllUserInfo();
    //    return Result;

    //}
    [HttpGet]
    [Route("GetAllUsersInfo")]

    public IActionResult GetAllUsersInfo()
    {
        List<ResultGetAllUserInfoDto> Result =
            _userFacad.getAllUserInfoService.GetAllUserInfo();
        return new JsonResult(Result);

    }
    [HttpPost]
    [Route("InsertNewUser")]
    public ActionResult InsertNewUser(UserInsertFrm Request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultWithValidationDto<ResultInsertUserDto> Result = _userFacad.insertUserService.InsertUser(Request, resultGetTokenDto);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("UpdateUser")]
    public ActionResult UpdateUser(UserUpdateFrm Request)
    {
        ResultDto Result = _userFacad.updateUserService.UpdateUser(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("RegisterUserByAdminMoreInfo")]
    public ActionResult RegisterUserByAdminMoreInfo(RegisterUserAdminMoreInfoFrm Request)
    {
        ResultDto
            Result = _userFacad.registerUserAdminMoreInfoService.RegisterUserAdminMoreInfo(Request);
        return new JsonResult(Result);
    }

    //[HttpPost]
    //[Route("UpdateUserByAdmin")]
    //public ActionResult UpdateUserByAdmin(UserUpdateUserByAdminFrm Request)
    //{
    //    ResultDto<ResultUpdateUserByAdminDto>
    //      Result = _userFacad.updateUserByAdminService.UpdateUserByAdmin(Request);
    //    return new JsonResult(Result);
    //}

    [HttpPost]
    [Route("RegisterUserByAdminMobile")]
    public ActionResult RegisterUserByAdminMobile(RegisterUserByAdminMobileFrm Request)
    {
        ResultDto
            Result = _userFacad.registerUserByAdminMobileService.RegisterUserByAdminMobile(Request);
        return new JsonResult(Result);
    }

    //[HttpPost]
    //[Route("RegisterUserByAdminNationalCode")]
    //public ActionResult RegisterUserByAdminNationalCode(RegisterUserByAdminNationalCodeFrm Request)
    //{
    //    ResultDto<ResultRegisterUserByAdminNationalCodeDto>
    //      Result = _userFacad.registerUserByAdminNationalCodeService.RegisterUserByAdminNationalCode(Request);
    //    return new JsonResult(Result);
    //}

    [HttpPost]
    [Route("DeleteUserByAdmin")]
    public async Task<ActionResult> DeleteUserByAdmin(RequestDeleteUserDto Request)
    {
        ResultDto Result = await _userFacad.deleteUserByAdminService.DeleteUserByAdmin(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetUserWithId")]
    public ActionResult GetUserWithId(RequestGetUserWithIdDto Request)
    {
        ResultDto<ResultGetUserWithIdDto>
            Result = _userFacad.getUserWithIdService.GetUserWithId(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("SetLanguage")]
    public ActionResult SetLanguage(RequestSetLanguageFrm Request)
    {
        return new JsonResult("");
    }

    //[HttpPost]
    //[Route("GetUserAllDetailsForEdit")]
    //public ActionResult GetUserAllDetailsForEdit(RequestGetUserAllDetailsForEditDto Request)
    //{
    //    ResultDto<ResultUserAllDetailsForEditDto>
    //       Result = _userFacad.getUserAllDetailsForEditService.GetUserAllDetailsForEdit(Request);
    //    return new JsonResult(Result);
    //}

    [HttpPost]
    [Route("GetAllLanguageForUserInsert")]
    public ActionResult GetAllLanguageForUserInsert()
    {
        ResultDto<List<ResultGetAllLanguageForUserDto>> Result =
            _userFacad.getAllLanguageForUserInsertService.GetAllLanguageForUserInsert();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetUserAllDetails")]
    public ActionResult GetUserAllDetails(RequestGetUserAllDetailsDto Request)
    {
        ResultDto<ResultUserAllDetailsDto>
            Result = _userFacad.getUserAllDetailsService.GetUserAllDetails(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetUserRoles")]
    public ActionResult GetUserRoles(RequestUserRolesDto Request)
    {
        ResultDto<List<ResultUserRolesDto>>
            Result = _userFacad.getUserInfoRolesService.GetRolesWithId(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetCountryForUserInsert")]
    public ActionResult GetCountryForUserInsert()
    {
        ResultDto<List<ResultAllCountryForUserInsertDto>>
            Result = _userFacad.getCountryForUserInsertService.GetCountryForUserInsert();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetUserGuilds")]
    public ActionResult GetUserGuilds(RequestUserGuildsDto Request)
    {
        ResultDto<List<ResultUserGuildsDto>>
            Result = _userFacad.getUserInfoGuildsService.GetGuildsWithId(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetUserInfoUserGroups")]
    public ActionResult GetUserInfoUserGroups(RequestUserInfoUserGroupsDto Request)
    {
        ResultDto<List<ResultUserInfoUserGroupsDto>>
            Result = _userFacad.getUserInfoUserGroupsService.GetUserInfoUserGroups(Request);
        return new JsonResult(Result);
    }


    [HttpPost]
    [Route("InsertUserRole")]
    public ActionResult InsertUserRole(RequestUserRoleListForInsertDto Request)
    {
        ResultDto Result = _userFacad.insertUserRoleService.InsertUserRole(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("InsertUserInfoUserGroups")]
    public ActionResult InsertUserInfoUserGroups(RequestUserInfoUserGroupListForInsertDto Request)
    {
        ResultDto Result = _userFacad.insertUserInfoUserGroupsService.InsertUserInfoUserGroups(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("CheckUserRegisterRemainStep")]
    public ActionResult CheckUserRegisterRemainStep(RequestCheckUserRegisterRemainStepDto Request)
    {
        ResultDto<List<ResultUserRegisterRemainStepDto>> Result =
            _userFacad.checkUserRegisterRemainStepService.CheckUserRegisterRemainStep(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllRolesForUser")]
    public ActionResult GetAllRolesForUser()
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto<List<ResultAllRolesForUserDto>> Result = _userFacad.getAllRolesForUserService.GetAllRolesForUser(resultGetTokenDto);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetCurrentLanguageForUser")]
    [AllowAnonymous]
    public ActionResult GetCurrentLanguageForUser(RequestGetCurrentLanguageForUserDto Request)
    {
        ResultDto<ResultGetCurrentLanguageForUserDto> Result = _userFacad.getCurrentLanguageService.GetCurrentLanguage(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("UpdateCurrentLanguage")]
    public ActionResult UpdateCurrentLanguage(RequestUpdateCurrentLanguageDto Request)
    {
        ResultDto<ResultUpdateCurrentLanguageDto> Result = _userFacad.updateCurrentLanguageService.UpdateCurrentLanguage(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllUserGroupsForUser")]
    public ActionResult GetAllUserGroupsForUser()
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto<List<ResultGetAllUserGroupForUserDto>> Result = _userFacad.getAllUserGroupForUserService.GetAllUserGroupForUser(resultGetTokenDto);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("ActiveDeActiveUser")]
    public ActionResult ActiveDeActiveUser(ActiveDeActiveUserFrm request)
    {
        ResultDto Result = _userFacad.activeDeActiveUserService.ActiveDeActiveUser(request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("InsertUserMedia")]
    public ActionResult InsertUserMedia([FromForm] NewUserMediaFrm Request)
    {
        ResultDto Result =
            _userFacad.insertUserMediaService.InsertUserMedia(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllUserMedia")]
    public ActionResult GetAllUserMedia(RequestGetAllUserInfoMediaDto Request)
    {
        ResultDto<List<ResultGetAllUserInfoMediaDto>> Result =
            _userFacad.getAllUserInfoMediaService.GetAllUserInfoMedia(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetSocialNumberTypeForUpdateUser")]
    public ActionResult GetSocialNumberTypeForUpdateUser()
    {
        ResultDto<List<ResultGetSocialNumberTypeForUpdateUserDto>> Result =
            _userFacad.getSocialNumberTypeForUpdateUserService.GetSocialNumberTypeForUpdateUser();
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("DeleteUserMedia")]
    public ActionResult DeleteUserMedia(RequestDeleteUserInfoMediaDto Request)
    {
        ResultDto Result =
            _userFacad.deleteUserMediaService.DeleteUserMedia(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetWorkFollowForUser")]
    public ActionResult GetWorkFollowForUser(RequestWorkFollowForUserDto Request)
    {
        var Result =
            _userFacad.getWorkFollowForUserService.GetWorkFollowForUser(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetMediaTypeForUserMedia")]
    public ActionResult GetMediaTypeForUserMedia()
    {
        var Result =
            _userFacad.getMediaTypeForUserMediaService.GetMediaTypeForUserMedia();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetUserMediaWithId")]
    public ActionResult GetUserMediaWithId(RequestUserMediaWithIdDto Request)
    {
        ResultDto<ResultUserMediaWithIdDto> Result = _userFacad.getUserMediaWithIdService.GetUserMediaWithId(Request);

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
    [Route("GetUserThumb")]
    public ActionResult GetUserThumb(RequestGetUserThumbDto Request)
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
    [HttpGet]
    [Route("GetSocialTypeForInsertUser")]
    public ActionResult GetSocialTypeForInsertUser()
    {
        var Result =
            _userFacad.getSocialTypeForInsertUserService.GetSocialTypeForInsertUser();
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("CheckPhoneNumberUser")]
    [DisplayName("چک کردن تلفن همراه")]
    public ActionResult CheckPhoneNumberUser(UserCheckMobileFrm reqFrm)
    {
        var Result =
            _userFacad.checkMobileUserService.CheckMobileUser(reqFrm);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("DeleteMultipleUsers")]
    [DisplayName("حذف چند کاربر")]
    public async Task<ActionResult> DeleteMultipleUsers(List<RequestDeleteMultipleUsersByAdminDto> reqFrm)
    {
        var Result = await _userFacad.deleteMultipleUsersByAdminService.DeleteMultipleUsersByAdmin(reqFrm);
        return new JsonResult(Result);
    }

    /// <summary>
    /// گرفتن راننده ها
    /// </summary>
    /// <returns></returns>
    [HttpGet("[action]")]
    public async Task<ActionResult<ResultDto<Dictionary<Guid, string>>>> GetDriversInDictionary([FromQuery] RequestGetDriversInDictionaryDto request)
    {
        var result = new ResultDto<Dictionary<Guid, string>>()
        {
            IsSuccess = true,
            Data = await _userFacad.GetDriversInDictionaryService.ExecuteAsync(request)
        };
        return Ok(result);
    }

    /// <summary>
    /// گرفتن توزیع کننده ها
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpGet("[action]")]
    public async Task<ActionResult<ResultDto<Dictionary<Guid, string>>>> GetDistributorsInDictionary([FromQuery] RequestGetDistributorsInDictionaryDto request)
    {
        var result = new ResultDto<Dictionary<Guid, string>>()
        {
            IsSuccess = true,
            Data = await _userFacad.GetDistributorsInDictionaryService.ExecuteAsync(request)
        };
        return Ok(result);
    }

    [HttpPost]
    [Route("ChangePasswordUserByAdmin")]
    [DisplayName("ریست پسورد کاربر")]
    public async Task<ActionResult> ChangePasswordUserByAdmin(ChangePasswordUserByAdminFrm reqFrm)
    {
        var Result = await _userFacad.ChangePasswordUserByAdminService.ChangePasswordUserByAdmin(reqFrm);
        return new JsonResult(Result);
    }
}