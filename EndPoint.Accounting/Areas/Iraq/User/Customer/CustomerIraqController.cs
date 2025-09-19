using Accounting.Application.Interface.OtherSection.FacadPattern.IraqSection.Users;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Commands.CreateCustomerPlaceInfoForIraq;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Forms;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Iraq.User.Customer;

[Route("api/[controller]/[action]")]
[ApiController]
public class CustomerIraqController(ICustomerIraqFacad customerIraqFacad) : ControllerBase
{
    private readonly ICustomerIraqFacad _customerIraqFacad = customerIraqFacad;

    /// <summary>
    /// ثبت نام کاربر
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<ActionResult> InsertNewCustomerForIraq(CustomerInsertIraqFrm request)
    {
        var result = await _customerIraqFacad.InsertCustomerIraqService.InsertCustomerIraq(request);
        return new JsonResult(result);
    }

    /// <summary>
    /// تایید حساب کاربری
    /// </summary>
    /// <param name="email"></param>
    /// <param name="activationToken"></param>
    /// <returns></returns>
    [HttpGet]
    public async Task<ActionResult> ConfirmEmailIraq(string email, Guid activationToken)
    {
        var result = await _customerIraqFacad.confirmEmailIraqService.ConfirmEmailIraq(email, activationToken);
        if (!result.IsSuccess)
        {
            return BadRequest(result);
        }
        //var url = "http://127.0.0.1:4500";
        var url = "https://ghaffari-iq.com";

        return Redirect($"{url}/activation-account.html");
    }

    /// <summary>
    /// ایجاد مغازه برای عراق
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<ActionResult<ResultDto<ResultCreateCustomerPlaceInfoForIraqDto>>> CreateCustomerPlaceInfoForIraq(RequestCreateCustomerPlaceInfoForIraqDto request)
    {
        var result = await _customerIraqFacad.CreateCustomerPlaceInfoForIraqService.ExecuteAsync(request);
        return Ok(result);
    }
}
