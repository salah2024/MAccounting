namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetConfirmedFactorsForOutgoingRemittance;

/// <summary>
/// نمایش فاکتور ها در صفحه حواله خروج
/// </summary>
public class GetFactorForOutgoingRemittanceDto
{
    /// <summary>
    /// شناسه
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// شماره فاکتور
    /// </summary>
    public string Code { get; set; }

    /// <summary>
    /// نام صاحب مغازه
    /// </summary>
    public string CustomerFullName { get; set; }

    /// <summary>
    /// تاریخ ایجاد
    /// </summary>
    public string InsertDateTime { get; set; }

    /// <summary>
    /// نوع پرداخت فاکتور
    /// چک، ترکیبی، نقد و غیره
    /// </summary>
    public string PayType { get; set; }

    /// <summary>
    /// قیمت نهایی فاکتور
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// تعداد سطر های داخل فاکتور
    /// </summary>
    public int RowCount { get; set; }

    /// <summary>
    /// تعداد اقلام داخل فاکتور
    /// </summary>
    public long ItemCount { get; set; }

    /// <summary>
    /// توضیحات
    /// </summary>
    public string? Description { get; set; }
}