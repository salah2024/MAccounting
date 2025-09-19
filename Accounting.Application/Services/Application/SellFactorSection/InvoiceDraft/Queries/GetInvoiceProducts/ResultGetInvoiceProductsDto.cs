namespace Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Queries.GetInvoiceProducts;

/// <summary>
/// نتیجه گرفتن محصولات یک پیش فاکتور
/// </summary>
public class ResultGetInvoiceProductsDto
{
    /// <summary>
    /// نام محصول
    /// </summary>
    public string ProductTitle { get; set; } = null!;

    /// <summary>
    /// قیمت محصول
    /// </summary>
    public decimal ProductPrice { get; set; }

    /// <summary>
    /// تعداد محصول در پیش فاکتور
    /// </summary>
    public int Count { get; set; }
}