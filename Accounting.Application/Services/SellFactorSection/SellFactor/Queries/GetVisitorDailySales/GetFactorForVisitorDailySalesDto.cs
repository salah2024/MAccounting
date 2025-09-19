using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetVisitorDailySales;

/// <summary>
/// /نمایش فاکتور در صفحه فروش روزانه ویزیتور
/// </summary>
public class GetFactorForVisitorDailySalesDto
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