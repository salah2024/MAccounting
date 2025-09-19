using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetVisitorDailySales;

namespace Accounting.Application.Dtos;

/// <summary>
/// دیتا برای صفحه فروش روزانه ویزیتور
/// </summary>
public class GetDataForVisitorDailySalesDto
{
    /// <summary>
    /// فاکتور ها
    /// </summary>
    public List<GetFactorForVisitorDailySalesDto> Factors { get; set; }

    /// <summary>
    /// تعداد کل فاکتور ها
    /// </summary>
    public long FactorCount { get; set; }

    /// <summary>
    /// تعداد سطر های کل فاکتور ها
    /// </summary>
    public long FactorRowCount { get; set; }

    /// <summary>
    /// تعداد اقلام کل فاکتور ها
    /// </summary>
    public long FactorItemCount { get; set; }

    /// <summary>
    /// میانگین سطر های کل فاکتور ها
    /// </summary>
    public double FactorItemsAverage
    {
        get
        {
            if (FactorCount == 0)
                return 0;
            return Math.Floor((double)FactorRowCount / FactorCount * 10) / 10;
        }
    }

    /// <summary>
    /// مجموع قیمت کل فاکتور ها
    /// </summary>
    public decimal FactorTotalPrice { get; set; }

    /// <summary>
    /// گزارش گیرنده
    /// فرد داخل سیستم
    /// </summary>
    public string CurrentUserFullName { get; set; }
}