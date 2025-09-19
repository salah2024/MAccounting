using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Services.UserSection.User.Commands.LoginUser;
using Accounting.Application.Services.UserSection.User.Commands.RefreshToken;
using Accounting.Application.Services.UserSection.User.Forms;
using Accounting.Application.Services.UserSection.User.Queries.CheckForDuplicateMobile;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.UserManagement.Controllers;

[Route("api/[controller]")]
[ApiController]
    
public class LoginController : ControllerBase
{
    private IUserFacad _userFacad;
    public LoginController(IUserFacad userFacad)
    {
        _userFacad = userFacad;
    }

    [HttpPost]
    [Route("LoginUser")]
    [AllowAnonymous]
    public Task<ResultDto<ResultLoginUserDto>> LoginUser([FromBody] UserLoginFrm userLoginFrm)
    {
        var result =  _userFacad.loginUserService.CheckUserLogin(userLoginFrm);
        return result;
    }

    //[HttpPost]
    //[Route("LoginUserWithVerificationCode")]
    //public ActionResult LoginUserWithVerificationCode(UserLoginWithVerificationCodeFrm userLoginWithVerificationCodeFrm)
    //{

    //    ResultDto<ResultLoginUserWithVerificationCodeDto> result =
    //       _userFacad.loginUserWithVerificationCodeService.CheckLoginWithVerificationCode(userLoginWithVerificationCodeFrm);
    //    return new JsonResult(result);
    //}
    //[HttpPost]
    //[Route("IsExistNationalCode")]
    //public ActionResult IsExistNationalCode(UserCheckNationalCodeFrm request)
    //{
    //    ResultDto result = _userFacad.checkNationalCodeUserService.CheckNationalCodeUser(request);
    //    return new JsonResult(result);
    //}
    [HttpPost]
    [Route("IsExistMobile")]
    public ActionResult IsExistMobile(UserCheckMobileFrm request)
    {
        ResultDto result = _userFacad.checkMobileUserService.CheckMobileUser(request);
        return new JsonResult(result);
    }

    [HttpGet("[action]")]
    public async Task<ActionResult<ResultDto<bool>>> CheckMobileNumber([FromQuery]RequestCheckForDuplicateMobileDto request)
    {
        var result = new ResultDto<bool>
        {
            IsSuccess = true,
            Data = await _userFacad.CheckForDuplicateMobileService.ExecuteAsync(request)
        };
        // آیا شماره تلفن تکراری است
        if (result.Data)
        {
            result.Message = "این شماره تلفن از قبل داخل سیستم وجود دارد";
            return BadRequest(result);
        }
        return Ok(result);
    }
    [HttpPost]
    [Route("RefreshToken")]
    [AllowAnonymous]
    public ActionResult RefreshToken(RequestRefreshTokenDto reqFrm)
    {
        var Result =
            _userFacad.refreshTokenService.RefreshToken(reqFrm);
        return new JsonResult(Result);
    }
}