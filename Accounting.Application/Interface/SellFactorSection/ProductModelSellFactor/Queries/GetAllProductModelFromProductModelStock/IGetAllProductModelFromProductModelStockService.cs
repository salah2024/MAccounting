using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllProductModelFromProductModelStock;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Queries.GetAllProductModelFromProductModelStock;



public interface IGetAllProductModelFromProductModelStockService
{
    ResultDto<List<ProductModelForProductModelStockDto>>
        GetAllProductModelFromProductModelStock(RequestGetAllProductModelFromProductModelStockDto Request);
}