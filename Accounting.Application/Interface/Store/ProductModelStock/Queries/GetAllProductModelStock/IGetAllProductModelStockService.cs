using Accounting.Application.Services.Store.ProductModelStock.Queries.GetAllProductModelStock;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.ProductModelStock.Queries.GetAllProductModelStock;

public interface IGetAllProductModelStockService
{
    ResultDto<List<ResultGetAllProductModelStockDto>> GetAllProductModelStock(RequestGetAllProductModelStockDto Request, string LangId);
}