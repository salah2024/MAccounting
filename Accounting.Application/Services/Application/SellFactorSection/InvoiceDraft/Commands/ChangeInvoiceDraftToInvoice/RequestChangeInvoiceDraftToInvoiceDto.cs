namespace Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Commands.ChangeInvoiceDraftToInvoice;

/// <summary>
/// درخواست برای تغییر وضعیت پیش فاکتور
/// </summary>
public class RequestChangeInvoiceDraftToInvoiceDto
{
    /// <summary>
    /// این فاکتور برای کدام کاربر ثبت شود
    /// </summary>
    public Guid? UserId { get; set; }
}