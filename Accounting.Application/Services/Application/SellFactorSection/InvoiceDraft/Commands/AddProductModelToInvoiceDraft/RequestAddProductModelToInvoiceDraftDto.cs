using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Commands.AddProductModelToInvoiceDraft;

/// <summary>
/// درخواست افزودن محصول به پیش فاکتور
/// </summary>
public class RequestAddProductModelToInvoiceDraftDto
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