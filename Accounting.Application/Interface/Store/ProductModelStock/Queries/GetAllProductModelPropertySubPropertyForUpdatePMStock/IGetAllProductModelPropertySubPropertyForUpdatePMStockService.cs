using Accounting.Application.Services.Store.ProductModelStock.Queries.GetAllProductModelPropertySubPropertyForUpdatePMStock;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.ProductModelStock.Queries.GetAllProductModelPropertySubPropertyForUpdatePMStock;



public interface IGetAllProductModelPropertySubPropertyForUpdatePMStockService
{
    ResultDto<List<ResultPSForUpdateProductModelStockDto>> 
        GetAllProductModelPropertySubPropertyForUpdatePMStock(RequestPSForUpdateProductModelStockDto Request,string LangId);
}