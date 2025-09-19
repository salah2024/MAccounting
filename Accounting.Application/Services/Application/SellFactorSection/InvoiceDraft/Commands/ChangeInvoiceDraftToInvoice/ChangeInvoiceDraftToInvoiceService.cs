using System.Globalization;
using Accounting.Application.Interface.Application.SellFactorSection.InvoiceDraft.Commands;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Common.Senders.Sms;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Commands.ChangeInvoiceDraftToInvoice;

public class ChangeInvoiceDraftToInvoiceService(
    IDataBaseContext context,
    IHttpContextAccessor httpContextAccessor,
    IDateTimeService dateTimeService) : IChangeInvoiceDraftToInvoiceService
{
    private const string SaedPanahPhoneNumber = "09186664093";
    private readonly IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IDateTimeService _dateTimeService = dateTimeService;

    public async Task<ResultDto> ExecuteAsync(RequestChangeInvoiceDraftToInvoiceDto request)
    {
        var userId = _httpContextAccessor.HttpContext.GetLoggedInUserId();
        var result = new ResultDto();
        var invoiceDraft = await _context.InvoiceDrafts
            .Where(x => x.UserId == userId)
            .Where(x => x.IsConfirm == false)
            .Where(x => x.Products.Any())
            .Include(x => x.Products)
            .ThenInclude(x => x.ProductModel)
            .FirstOrDefaultAsync();

        if (invoiceDraft != null)
        {
            if (_httpContextAccessor.HttpContext.IsCurrentUserHasManagerRole() ||
                _httpContextAccessor.HttpContext.IsCurrentUserHasOperatorRole())
            {
                if (request.UserId != null)
                {
                    invoiceDraft.UserId = request.UserId.Value;
                }
            }

            invoiceDraft.IsConfirm = true;
            invoiceDraft.ConfirmDateTime = _dateTimeService.GetDateTimeNow();
            await _context.SaveChangesAsync();

            var saedPanahId = Guid.Parse("3022c6e3-7c63-4ec6-b0df-caa2f9b8885b");
            if (_httpContextAccessor.HttpContext.GetLoggedInUserId() != saedPanahId)
            {
                var sumPrice = invoiceDraft.Products.Sum(x => x.Count * x.ProductModel.SellPrice);
                sumPrice = Math.Truncate(sumPrice!.Value);
                await KaveNegar.SendFactorSms(SaedPanahPhoneNumber, "RegisterFactor", invoiceDraft.Number.ToString(), sumPrice!.Value.ToString(CultureInfo.InvariantCulture));
            }
        }

        result.IsSuccess = true;
        return result;
    }
}