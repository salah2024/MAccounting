namespace Accounting.Application.Services.Application.ProductSection.ProductModel.Queries.GetProductModels;

/// <summary>
/// خروجی نمایش مدل های محصولات
/// </summary>
public class ResultGetProductModelsDto
{
    /// <summary>
    /// آیدی محصول
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// عکس محصول
    /// </summary>
    public string? Image { get; set; }

    /// <summary>
    /// قیمت محصول
    /// </summary>
    public decimal? Price { get; set; }

    /// <summary>
    /// عنوان محصول
    /// </summary>
    public string Title { get; set; } = null!;

    /// <summary>
    /// عنوان دسته بندی
    /// </summary>
    public string CategoryTitle { get; set; } = null!;

    /// <summary>
    /// آیا این محصول در انبار هست
    /// </summary>
    public bool InStock { get; set; }

    /// <summary>
    /// عکس محصول
    /// </summary>
    public string BrandImage { get; set; } = null!;

    /// <summary>
    /// کد جهان پیوند
    /// </summary>
    public int JpProductId { get; set; }

    /// <summary>
    /// موجودی محصول بر اساس پایگاه داده جهان پیوند
    /// فقط مدیر سیستم این مورد را می بیند
    /// </summary>
    public long? JpProductStock { get; set; }

    /// <summary>
    /// تعداد این محصول در پیش فاکتور
    /// </summary>
    public int? CountInInvoiceDraft { get; set; }

    /// <summary>
    /// وضعیت موجودی
    /// </summary>
    public StockStatus StockStatus { get; private set; }

    public void SetStockStatus(long productStock)
    {
        if (CountInInvoiceDraft == productStock)
            StockStatus = StockStatus.CartCountEqualToStock;
        else if (CountInInvoiceDraft > productStock)
            StockStatus = StockStatus.CartCountGreaterThanStock;
        else
            StockStatus = StockStatus.CartCountLessThanStock;
    }
}