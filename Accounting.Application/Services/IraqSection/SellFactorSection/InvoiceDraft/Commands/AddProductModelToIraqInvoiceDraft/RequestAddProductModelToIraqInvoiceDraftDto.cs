using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.IraqSection.SellFactorSection.InvoiceDraft.Commands.AddProductModelToIraqInvoiceDraft;

/// <summary>
/// درخواست افزودن محصول به پیش فاکتور عراق
/// </summary>
public class RequestAddProductModelToIraqInvoiceDraftDto
{
    /// <summary>
    /// آیدی محصول
    /// </summary>
    public Guid ProductModelId { get; set; }

    /// <summary>
    /// چه تعداد محصولی به سبد خرید افزوده شود
    /// </summary>
    [Range(0, int.MaxValue)]
    public int Count { get; set; }

    public Guid? CustomerPlaceInfoId { get; set; }
}