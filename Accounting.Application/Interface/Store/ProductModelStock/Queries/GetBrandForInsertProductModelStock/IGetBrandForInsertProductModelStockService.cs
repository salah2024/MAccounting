using Accounting.Application.Services.ProductSection.Product.Queries.GetBrandsForProductInsert;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.ProductModelStock.Queries.GetBrandForInsertProductModelStock;

public interface IGetBrandForInsertProductModelStockService
{
    ResultDto<List<ResultBrandsForProductInsertDto>> GetBrandForInsertProductModelStock();
}