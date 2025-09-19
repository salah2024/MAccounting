namespace Accounting.Application.Services.IraqSection.SellFactorSection.InvoiceDraft.Commands.AddProductModelToIraqInvoiceDraft;

/// <summary>
/// خروجی افزودن محصول به پیش فاکتور عراق
/// </summary>
public class ResultAddProductModelToIraqInvoiceDraftDto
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
    /// موجودی این محصول به اتمام رسیده است
    /// </summary>
    public bool ProductOutOfStock { get; set; }
}