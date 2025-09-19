using Accounting.Application.Services.SellFactorSection.ProductModelStockSellFactor.Queries.GetSellFactorItemsForOutgoingRemittance;

namespace Accounting.Application.Interface.SellFactorSection.ProductModelStockSellFactor.Queries.GetSellFactorItemsForOutgoingRemittance;

public interface IGetSellFactorItemsForOutgoingRemittanceService
{
    /// <summary>
    /// گرفتن محصولات داخل فاکتور فروش برای صفحه حوال خروج
    /// </summary>
    /// <returns></returns>
    Task<(List<ResultSellFactorItemForOutgoingRemittanceDto> Items, long ListCount)> ExecuteAsync(RequestGetFactorItemForOutgoingRemittanceDto request);
}