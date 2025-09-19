using Accounting.Application.Services.Store.ProductModelStock.Queries.StoreGetValueTypeForProductModelStockOff;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.ProductModelStock.Queries.StoreGetValueTypeForProductModelStockOff;

public interface IStoreGetValueTypeForProductModelStockOffService
{
    ResultDto<List<ResultValueTypeForProductModelStockOffDto>> GetValueTypeForProductModelStockOff();
}