namespace Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Queries.GetUserInvoiceDraftProducts;

/// <summary>
/// خروجی گرفتن تمامی محصولات داخل سبد خرید کاربر
/// </summary>
public class ResultGetUserInvoiceDraftProductsDto
{
    /// <summary>
    /// محصولات
    /// </summary>
    public List<ProductInGetUserInvoiceDraftProductsDto> Products { get; set; } = null!;

    /// <summary>
    /// قیمت کل سبد خرید کاربر
    /// </summary>
    public long TotalPrice => (long)Products.Sum(x => x.CountInInvoiceDraft * x.Price);

    /// <summary>
    /// تعداد کل آیتم های داخل سبد خرید
    /// </summary>
    public int TotalCount => Products.Sum(x => x.CountInInvoiceDraft);
}