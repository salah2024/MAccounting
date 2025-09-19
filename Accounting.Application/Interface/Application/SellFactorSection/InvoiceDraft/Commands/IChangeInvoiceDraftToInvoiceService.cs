using Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Commands.ChangeInvoiceDraftToInvoice;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.SellFactorSection.InvoiceDraft.Commands;

public interface IChangeInvoiceDraftToInvoiceService
{
    /// <summary>
    /// تبدیل پیش فاکتور به فاکتور
    /// </summary>
    /// <returns></returns>
    Task<ResultDto> ExecuteAsync(RequestChangeInvoiceDraftToInvoiceDto request);
}