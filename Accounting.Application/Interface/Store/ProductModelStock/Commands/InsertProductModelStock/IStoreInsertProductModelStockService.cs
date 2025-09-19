using Accounting.Application.Services.Store.ProductModelStock.Commands.InsertProductModelStock;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.ProductModelStock.Commands.InsertProductModelStock;

public interface IStoreInsertProductModelStockService
{
    ResultDto InsertProductModelStock(InsertProductModelStockDto request);
}