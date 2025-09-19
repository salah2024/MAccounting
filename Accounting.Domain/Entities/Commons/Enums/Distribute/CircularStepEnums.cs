namespace Accounting.Domain.Entities.Commons.Enums.Distribute;

/// <summary>
/// نوع فروش پله بخشنامه
/// </summary>
public enum SellType : byte
{
    /// <summary>
    /// تعدادی
    /// </summary>
    Numbers,

    /// <summary>
    /// مبلغ
    /// </summary>
    Price
}

/// <summary>
/// نوع جایزه پله بخشنامه
/// </summary>
public enum PrizeType : byte
{
    /// <summary>
    /// محصول / کالا
    /// </summary>
    Product,

    /// <summary>
    /// تخفیف
    /// </summary>
    Discount,

    /// <summary>
    /// فرجه پرداخت
    /// </summary>
    PaymentDeadLine
}