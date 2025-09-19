namespace Accounting.Application.Services.ProductSection.ProductModel.Commands.UpdateProductModelStockToMax;

/// <summary>
/// خروجی به روز رسانی موجودی یک محصول به کل موجودی محصول
/// </summary>
public class ResultUpdateProductModelStockToMaxDto
{
    /// <summary>
    /// تعداد کل موجودی محصول
    /// </summary>
    public int Count { get; set; }
}