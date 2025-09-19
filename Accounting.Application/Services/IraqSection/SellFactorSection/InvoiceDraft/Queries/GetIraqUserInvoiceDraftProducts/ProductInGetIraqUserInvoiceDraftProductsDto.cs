using Accounting.Application.Services.Application.ProductSection.ProductModel.Queries.GetProductModels;

namespace Accounting.Application.Services.IraqSection.SellFactorSection.InvoiceDraft.Queries.GetIraqUserInvoiceDraftProducts;

/// <summary>
/// محصولات برای صفحه نمایش تمامی محصولات کاربر در سبد خرید
/// عراق
/// </summary>
public class ProductInGetIraqUserInvoiceDraftProductsDto
{
    /// <summary>
    /// آیدی محصول
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// عکس محصول
    /// </summary>
    public string Image { get; set; } = null!;

    /// <summary>
    /// عنوان محصول
    /// </summary>
    public string Title { get; set; } = null!;

    /// <summary>
    /// عکس برند محصول
    /// </summary>
    public string BrandImage { get; set; } = null!;

    /// <summary>
    /// دسته بندی محصول
    /// </summary>
    public string CategoryTitle { get; set; } = null!;

    /// <summary>
    /// قیمت
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// تعداد این محصول در سبد خرید
    /// </summary>
    public int CountInInvoiceDraft { get; set; }

    public long ProductStock { get; set; }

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