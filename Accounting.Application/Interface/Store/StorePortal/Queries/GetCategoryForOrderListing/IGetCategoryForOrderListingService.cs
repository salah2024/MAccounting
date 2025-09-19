using Accounting.Application.Services.Store.ProductModelStock.Queries.GetCategoryForInsertProductModelStock;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.StorePortal.Queries.GetCategoryForOrderListing;

public interface IGetCategoryForOrderListingService
{
    ResultDto<List<ResultGetCategoryForInsertProductModelStockDto>> GetCategoryForOrderListing();
}
