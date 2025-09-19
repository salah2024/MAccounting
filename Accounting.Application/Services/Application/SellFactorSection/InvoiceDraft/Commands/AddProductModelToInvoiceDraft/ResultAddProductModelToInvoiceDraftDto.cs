namespace Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Commands.AddProductModelToInvoiceDraft;

/// <summary>
/// خروجی افزودن محصول به پیش فاکتور
/// </summary>
public class ResultAddProductModelToInvoiceDraftDto
{
    /// <summary>
    /// آیا تعداد درخواستی برابر با کل موجودی انبار است
    /// </summary>
    public bool CountEqualProductStock { get; set; }

    /// <summary>
    /// تعداد داخل سبد خرید را خومان برگشت میزنیم
    /// </summary>
    public int CountInCart { get; set; }

    /// <summary>
    /// موجودی این محصول در جهان پیوند به اتمام رسیده است
    /// </summary>
    public bool ProductOutOfStockInJp { get; set; }
}
