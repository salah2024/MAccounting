using Accounting.Application.Interface.OtherSection.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.Common.CalculateAveragePrice;

public static class clsCalculateAveragePrice
{
    public static decimal CalculateAveragePrice(IDataBaseContext _context ,decimal dCurrentPrice)
    {
        int intCount = _context.ProductModelStockHistories.Count();
        decimal dBuyPrice = _context.ProductModelStockHistories.Sum(x => x.BuyPrice);
        decimal dAll = dBuyPrice + dCurrentPrice;
        decimal dAvg = dAll / (intCount + 1);
        return dAvg;
    }
}
