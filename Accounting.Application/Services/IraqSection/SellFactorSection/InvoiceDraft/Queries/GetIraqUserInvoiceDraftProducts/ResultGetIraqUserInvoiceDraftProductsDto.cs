using Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Queries.GetUserInvoiceDraftProducts;

namespace Accounting.Application.Services.IraqSection.SellFactorSection.InvoiceDraft.Queries.GetIraqUserInvoiceDraftProducts;

/// <summary>
/// خروجی گرفتن تمامی محصولات داخل سبد خرید کاربر
/// عراق
/// </summary>
public class ResultGetIraqUserInvoiceDraftProductsDto
{
    /// <summary>
    /// محصولات
    /// </summary>
    public List<ProductInGetIraqUserInvoiceDraftProductsDto> Products { get; set; } = null!;

    /// <summary>
    /// قیمت کل سبد خرید کاربر
    /// </summary>
    public long TotalPrice => (long)Products.Sum(x => x.CountInInvoiceDraft * x.Price);

    /// <summary>
    /// تعداد کل آیتم های داخل سبد خرید
    /// </summary>
    public int TotalCount => Products.Sum(x => x.CountInInvoiceDraft);
}