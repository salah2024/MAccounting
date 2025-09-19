using Accounting.Application.Interface.IdentitySection;
using Accounting.Application.Interface.OtherSection.FacadPattern.Application.SellFactor;
using Accounting.Application.Interface.OtherSection.FacadPattern.SellFactor;
using Accounting.Application.Interface.OtherSection.FacadPattern.Store.BascketFavorite;
using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Commands.AddProductModelToInvoiceDraft;
using Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Commands.ChangeInvoiceDraftToInvoice;
using Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Queries.GetInvoiceProducts;
using Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Queries.GetNotPrintedInvoiceDrafts;
using Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Queries.GetUserInvoiceDraftProducts;
using Accounting.Application.Services.Application.Users.Commands.CreateSendDebtSmsLog;
using Accounting.Application.Services.UserSection.SendDebtSmsLog.Queries.GetSendDebtSmsLog;
using Accounting.Common.Dto;
using Accounting.Common.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using System.Diagnostics;
using Accounting.Application.Services.IraqSection.SellFactorSection.InvoiceDraft.Commands.AddProductModelToIraqInvoiceDraft;
using Accounting.Application.Services.IraqSection.SellFactorSection.InvoiceDraft.Queries.GetIraqUserInvoiceDraftProducts;

namespace EndPoint.Accounting.Areas.Application;

[Route("api/[controller]/[action]")]
[ApiController]
public class ApplicationInvoiceDraftController(
    IInvoiceDraftFacad invoiceDraftFacad,
    ISellFactorFacad sellFactorFacad,
    IApplicationUserManager userManager,
    ISendDebtSmsLogFacade sendDebtSmsLogFacade) : ControllerBase
{
    private readonly IInvoiceDraftFacad _invoiceDraftFacad = invoiceDraftFacad;
    private readonly ISendDebtSmsLogFacade _sendDebtSmsLogFacade = sendDebtSmsLogFacade;
    private readonly IApplicationUserManager _userManager = userManager;
    private readonly ISellFactorFacad _sellFactorFacad = sellFactorFacad;

    /// <summary>
    /// افزودن محصول به پیش فاکتور
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPost]
    [SemaphoreLock]
    public async Task<ActionResult<ResultDto<ResultAddProductModelToInvoiceDraftDto>>> Upsert(RequestAddProductModelToInvoiceDraftDto request)
    {
        var result = await _invoiceDraftFacad.AddProductModelToInvoiceDraftService.ExecuteAsync(request);
        return Ok(result);
    }

    /// <summary>
    /// افزودن محصول به پیش فاکتور عراق
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPost]
    [SemaphoreLock]
    public async Task<ActionResult<ResultDto<ResultAddProductModelToIraqInvoiceDraftDto>>> UpsertIraq(RequestAddProductModelToIraqInvoiceDraftDto request)
    {
        var result = await _invoiceDraftFacad.AddProductModelToIraqInvoiceDraftService.ExecuteAsync(request);
        return Ok(result);
    }

    /// <summary>
    /// گرفتن محصولات داخل سبد خرید کاربر
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    public async Task<ActionResult<ResultDto<ResultGetUserInvoiceDraftProductsDto>>> GetUserInvoiceDraftProducts()
    {
        var result = await _sellFactorFacad.GetUserInvoiceDraftProductsService.ExecuteAsync();
        return Ok(result);
    }

    /// <summary>
    /// گرفتن محصولات داخل سبد خرید کاربر
    /// عرافق
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    public async Task<ActionResult<ResultDto<ResultGetIraqUserInvoiceDraftProductsDto>>> GetIraqUserInvoiceDraftProducts([FromQuery]RequestGetIraqUserInvoiceDraftProductsDto request)
    {
        var result = await _sellFactorFacad.GetIraqUserInvoiceDraftProductsService.ExecuteAsync(request);
        return Ok(result);
    }

    /// <summary>
    /// تبدیل پیش فاکتور کاربر به فاکتور نهایی
    /// </summary>
    /// <returns></returns>
    [HttpPost]
    [SemaphoreLock]
    public async Task<ActionResult<ResultDto>> Confirm(RequestChangeInvoiceDraftToInvoiceDto request)
    {
        var result = await _invoiceDraftFacad.ChangeInvoiceDraftToInvoiceService.ExecuteAsync(request);
        return Ok(result);
    }

    /// <summary>
    /// تبدیل پیش فاکتور کاربر به فاکتور نهایی
    /// عراق
    /// </summary>
    /// <returns></returns>
    [HttpPost]
    [SemaphoreLock]
    public async Task<ActionResult<ResultDto>> ConfirmIraq()
    {
        var result = await _invoiceDraftFacad.ChangeIraqInvoiceDraftToInvoiceService.ExecuteAsync();
        return Ok(result);
    }

    /// <summary>
    /// حذف پیش فاکتور تایید نشده کاربر
    /// </summary>
    /// <returns></returns>
    [HttpPost]
    public async Task<ActionResult> RemoveUserInvoiceDraft()
    {
        var result = await _invoiceDraftFacad.RemoveInvoiceDraftService.ExecuteAsync();
        return Ok(result);
    }

    /// <summary>
    /// گرفتن پیش فاکتور ها
    /// </summary>
    /// <returns></returns>
    [HttpPost]
    public async Task<ActionResult<ResultDto<List<ResultGetNotPrintedInvoiceDraftsDto>>>> GetNotPrintedInvoiceDrafts(
        RequestGetNotPrintedInvoiceDraftsDto request)
    {
        var result = await _invoiceDraftFacad.GetNotPrintedInvoiceDraftsService.ExecuteAsync(request);
        return Ok(result);
    }

    /// <summary>
    /// گرفتن محصولات یک پیش فاکتور
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<ActionResult> GetInvoiceProducts(RequestGetInvoiceProductsDto request)
    {
        var result = await _invoiceDraftFacad.GetInvoiceProductsService.ExecuteAsync(request);
        return Ok(result);
    }

    /// <summary>
    /// ارسال پیامک بدهی به مشتریان
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPost]
    [SemaphoreLock]
    public async Task<ActionResult> SendDebtSmsToCustomers(RequestCreateSendDebtSmsLogDto request)
    {
        var result = await _invoiceDraftFacad.CreateSendDebtSmsLogService.ExecuteAsync(request);
        return Ok(result);
    }

    /// <summary>
    /// دیتای اولیه برای صفحه ارسال پیامک مشتری 
    /// </summary>
    /// <returns></returns>
    [HttpPost]
    public async Task<ActionResult<ResultGetSendDebtSmsLogDto>> DataForSendSmsToCustomers(RequestGetSendDebtSmsLogDto request)
    {
        var result = await _sendDebtSmsLogFacade.GetSendDebtSmsLogService.ExecuteAsync(request);
        return Ok(result);
    }

    [HttpPost]
    public ActionResult GetCustomerPlaceInvoiceDrafts()
    {
        return Ok();
    }
}