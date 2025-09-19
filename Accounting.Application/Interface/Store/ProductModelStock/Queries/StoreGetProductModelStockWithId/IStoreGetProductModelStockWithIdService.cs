using Accounting.Application.Services.Store.ProductModelStock.Queries.StoreGetProductModelStockWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.ProductModelStock.Queries.StoreGetProductModelStockWithId;

public interface IStoreGetProductModelStockWithIdService
{
    ResultDto<ResultGetProductModelStockWithIdDto> GetProductModelStockWithId(RequestGetProductModelStockWithIdDto Request);
}