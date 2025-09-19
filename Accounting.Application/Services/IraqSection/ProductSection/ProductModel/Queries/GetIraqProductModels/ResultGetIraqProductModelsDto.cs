using Accounting.Application.Services.Application.ProductSection.ProductModel.Queries.GetProductModels;

namespace Accounting.Application.Services.IraqSection.ProductSection.ProductModel.Queries.GetIraqProductModels;

/// <summary>
/// خروجی نمایش مدل های محصولات
/// </summary>
public class ResultGetIraqProductModelsDto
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
    /// تعداد کل این محصول
    /// </summary>
    public long ProductStock { get; set; }

    /// <summary>
    /// عکس محصول
    /// </summary>
    public string BrandImage { get; set; } = null!;

    public string? CompanyCode { get; set; }

    /// <summary>
    /// تعداد این محصول در پیش فاکتور
    /// </summary>
    public int? CountInInvoiceDraft { get; set; }

    /// <summary>
    /// وضعیت موجودی
    /// </summary>
    public StockStatus StockStatus
    {
        get
        {
            if (CountInInvoiceDraft == ProductStock)
                return StockStatus.CartCountEqualToStock;
            if (CountInInvoiceDraft > ProductStock)
                return StockStatus.CartCountGreaterThanStock;
            return StockStatus.CartCountLessThanStock;
        }
    }
}