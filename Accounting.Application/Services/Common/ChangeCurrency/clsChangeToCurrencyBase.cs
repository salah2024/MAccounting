using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Domain.Entities.SellFactor;
using static Accounting.Domain.Entities.Commons.Enums.clsCurrencyEnum;

namespace Accounting.Application.Services.Common.ChangeCurrency;

public static class clsChangeToCurrencyBase
{
    public static decimal Change(clsCurrencyConversionRate currencyConversionRate, decimal? Price)
    {
        decimal Result = 0;
        if (currencyConversionRate != null)
        {
            decimal ConversionRate = currencyConversionRate.ConversionRate;
            decimal ResultPrice = ConversionRate * (Price == null ? 0 : Price.Value);
            Result = ResultPrice;
        }
        return Result;
    }
}
