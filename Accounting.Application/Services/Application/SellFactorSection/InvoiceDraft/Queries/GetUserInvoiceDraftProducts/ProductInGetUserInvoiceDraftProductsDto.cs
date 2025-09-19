using Accounting.Application.Services.Application.ProductSection.ProductModel.Queries.GetProductModels;

namespace Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Queries.GetUserInvoiceDraftProducts;

/// <summary>
/// محصولات برای صفحه نمایش تمامی محصولات کاربر در سبد خرید
/// </summary>
public class ProductInGetUserInvoiceDraftProductsDto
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
    /// آیدی محصول در جهان پیوند
    /// </summary>
    public int JpProductId { get; set; }

    /// <summary>
    /// تعداد این محصول در سبد خرید
    /// </summary>
    public int CountInInvoiceDraft { get; set; }

    /// <summary>
    /// تعداد این محصول در جهان پیوند
    /// </summary>
    public int JpProductStock { get; set; }

    /// <summary>
    /// آیا این محصول موجودی دارد ؟
    /// </summary>
    public bool InStock { get; set; }

    public StockStatus StockStatus { get; private set; }

    public void SetStockStatus(int productStock)
    {
        if (CountInInvoiceDraft == productStock)
            StockStatus = StockStatus.CartCountEqualToStock;
        else if (CountInInvoiceDraft > productStock)
            StockStatus = StockStatus.CartCountGreaterThanStock;
        else
            StockStatus = StockStatus.CartCountLessThanStock;
    }
}