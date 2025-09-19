using Accounting.Application.Services.Store.ProductModelStock.Commands.StoreUpdateProductModelStock;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.ProductModelStock.Commands.StoreUpdateProductModelStock;

public interface IStoreUpdateProductModelStockService
{
    ResultDto UpdateProductModelStock(UpdateProductModelStockDto request);
}