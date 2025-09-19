using Accounting.Application.Services.Store.ProductModelStock.Queries.GetUnitForInsertProductModelStock;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.ProductModelStock.Queries.GetUnitForInsertProductModelStock;

public interface IGetUnitForInsertProductModelStockService
{
    ResultDto<List<ResultUnitForInsertProductModelStockDto>> 
        GetUnitForInsertProductModelStock(RequestUnitForInsertProductModelStockDto Request, string LangId);
}