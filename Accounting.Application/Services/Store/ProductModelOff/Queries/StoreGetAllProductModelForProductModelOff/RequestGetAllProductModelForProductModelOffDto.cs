using Accounting.Common.Dto;

namespace Accounting.Application.Services.Store.ProductModelOff.Queries.StoreGetAllProductModelForProductModelOff;

public class RequestGetAllProductModelForProductModelOffDto
{
    public Guid? CategoryId { get; set; }
    public Guid? BrandId { get; set; }
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}