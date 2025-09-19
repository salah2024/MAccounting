namespace Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Queries.GetInvoiceProducts;

/// <summary>
/// درخواست برای گرفتن محصولات یک پیش فاکتور
/// </summary>
public class RequestGetInvoiceProductsDto
{
    /// <summary>
    /// آیدی پیش فاکتور
    /// </summary>
    public Guid InvoiceDraftId { get; set; }
}