namespace Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Queries.GetNotPrintedInvoiceDrafts;

/// <summary>
/// درخواست برای گرفتن فاکتور ها
/// </summary>
public class RequestGetNotPrintedInvoiceDraftsDto
{
    /// <summary>
    /// شماره صفحه
    /// </summary>
    public int Page { get; set; }

    /// <summary>
    /// نمایش فقط پرینت شده ها
    /// </summary>
    public bool ShowOnlyPrinted { get; set; }
}