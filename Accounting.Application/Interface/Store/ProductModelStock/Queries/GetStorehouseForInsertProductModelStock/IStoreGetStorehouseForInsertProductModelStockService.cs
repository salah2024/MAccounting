using Accounting.Application.Services.Store.ProductModelStock.Queries.GetStorehouseForInsertProductModelStock;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.ProductModelStock.Queries.GetStorehouseForInsertProductModelStock;

public interface IStoreGetStorehouseForInsertProductModelStockService
{
    ResultDto<List<ResultGetStorehouseForInsertProductModelStockDto>>
        GetStorehouseForInsertProductModelStock(RequestGetStorehouseForInsertProductModelStockDto Request);
}