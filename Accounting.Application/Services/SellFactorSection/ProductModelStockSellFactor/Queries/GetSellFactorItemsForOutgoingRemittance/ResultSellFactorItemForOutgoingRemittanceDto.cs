using Accounting.Domain.Entities.PropertySubProperty;

namespace Accounting.Application.Services.SellFactorSection.ProductModelStockSellFactor.Queries.GetSellFactorItemsForOutgoingRemittance;

/// <summary>
/// نمایش محصولات داخل فاکتور فروش برای نمایش در صفحه حواله خروج
/// </summary>
public class ResultSellFactorItemForOutgoingRemittanceDto
{
    /// <summary>
    /// دسته بندی محصول
    /// </summary>
    public string CategoryTitle { get; set; }

    /// <summary>
    /// عنوان محصول
    /// </summary>
    public string ProductTitle { get; set; }

    /// <summary>
    /// عنوان انبار ها
    /// </summary>
    public List<string> StorehouseTitles { get; set; }

    /// <summary>
    /// عنوان مدل های محصول
    /// </summary>
    public List<string> ProductModelTitles { get; set; }

    /// <summary>
    /// تعداد فروش
    /// </summary>
    public long Count { get; set; }

    /// <summary>
    /// خاصیت های محصول
    /// </summary>
    public IEnumerable<clsPropertySubProperty> ProductProperties { get; set; }
}