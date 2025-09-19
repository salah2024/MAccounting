using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Services.Application.Customer.Queries.GetAllCustomers;
using Accounting.Application.Services.UserSection.User.Commands.RegisterByMobile;
using Accounting.Application.Services.UserSection.User.Commands.VerifyCodeInRegistration;
using Accounting.Application.Services.UserSection.User.Queries.CheckForDuplicateMobile;
using Accounting.Application.Services.UserSection.User.Queries.SearchOnUsers;
using Accounting.Common.Dto;
using Accounting.Common.Helpers;
using Accounting.Persistence.Context;
using Recurly.Resources;
using Accounting.Application.Services.Application.Users.Commands.AddPhoneNumberToUser;

namespace EndPoint.Accounting.Areas.Application;

[Route("api/[controller]/[action]")]
[ApiController]
public class ApplicationUserController(
    IUserFacad userFacad,
    ICustomerFacad customerFacad) : ControllerBase
{
    private IUserFacad _userFacad = userFacad;
    private ICustomerFacad _customerFacad = customerFacad;

    /// <summary>
    /// ثبت نام اولیه مشتری با موبایل
    /// </summary>
    /// <returns></returns>
    [HttpPost]
    [SemaphoreLock]
    public async Task<ActionResult<ResultDto<ResultRegisterByMobileDto>>> RegistrationByMobile(RequestRegisterByMobileDto request)
    {
        return Ok();
        var result = await _userFacad.RegistrationByMobileService.ExecuteAsync(request);
        return Ok(result);
    }

    /// <summary>
    /// اعتبار سنجی کد تایید
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<ActionResult> VerifyCode(RequestVerifyCodeInRegistrationDto request)
    {
        var result = await _userFacad.VerifyCodeInRegistrationService.ExecuteAsync(request);
        return Ok(result);
    }

    /// <summary>
    /// جستجو روی کاربران برای سلکت 2
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpGet]
    public async Task<ActionResult> SearchOnUsers([FromQuery]RequestSearchOnUsersDto request)
    {
        var result = await _userFacad.SearchOnUsersService.ExecuteAsync(request);
        return Ok(new
        {
            items = result.Users,
            hasMore = result.HasMore
        });
    }

    [HttpPost]
    [SemaphoreLock]
    public async Task<ActionResult<ResultDto<ResultAddPhoneNumberToUserDto>>> AddUserPhoneNumberByVisitor(RequestAddPhoneNumberToUserDto request)
    {
        var result = await _userFacad.AddPhoneNumberToUserByVisitorService.ExecuteAsync(request);
        return Ok(result);
    }

    /// <summary>
    /// گرفتن تمامی مشتریان
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<ActionResult<ResultDto<ResultGetAllCustomersForAppDto>>> GetAllCustomers(RequestGetAllCustomersForApplicationDto request)
    {
        var result = await _customerFacad.GetAllCustomersForAppService.ExecuteAsync(request);
        return Ok(result);
    }
}