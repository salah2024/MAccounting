using Accounting.Common.Dto;

namespace Accounting.Application.Services.Store.ProductModelStock.Queries.GetAllProductModelStock;

public class RequestGetAllProductModelStockDto
{
    public Guid? CategoryId { get; set; }
    public Guid? BrandId { get; set; }
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}