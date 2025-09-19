namespace Accounting.Application.Services.Application.ProductSection.ProductModel.Queries.GetProductModels;

/// <summary>
/// وضعیت موجودی
/// </summary>
public enum StockStatus : byte
{
    // تعداد داخل سبد خرید برابر با کل موجودی محصول
    CartCountEqualToStock,

    // تعداد داخل سبد خرید بیشتر از از کل موجودی محصول
    CartCountGreaterThanStock,

    /// <summary>
    /// تعداد داخل سبد خرید کمتر از کل موجودی محصول
    /// </summary>
    CartCountLessThanStock
}