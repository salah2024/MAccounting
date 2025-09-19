using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetConfirmedFactorsForOutgoingRemittance;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetVisitorDailySales;

namespace Accounting.Application.Dtos;

/// <summary>
/// دیتا برای صفحه حواله خروج
/// </summary>
public class GetConfirmedFactorForOutgoingRemittanceDto
{
    /// <summary>
    /// فاکتور ها
    /// </summary>
    public List<GetFactorForOutgoingRemittanceDto> Factors { get; set; }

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
            return (double)FactorRowCount / FactorCount;
        }
    }

    /// <summary>
    /// مجموع قیمت کل فاکتور ها
    /// </summary>
    public decimal FactorTotalPrice { get; set; }
}