using Accounting.Common.Dto;

namespace Accounting.Application.Interface.IraqSection.SellFactorSection.InvoiceDraft.Commands;

public interface IChangeIraqInvoiceDraftToInvoiceService
{
    /// <summary>
    /// تبدیل پیش فاکتور به فاکتور
    /// عراق
    /// </summary>
    /// <returns></returns>
    Task<ResultDto> ExecuteAsync();
}
