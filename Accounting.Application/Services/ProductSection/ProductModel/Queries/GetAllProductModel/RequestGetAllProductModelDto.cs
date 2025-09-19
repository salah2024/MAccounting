using Accounting.Common.Dto;

namespace Accounting.Application.Services.ProductSection.ProductModel.Queries.GetAllProductModel;

public class RequestGetAllProductModelDto
{
    public Guid ProductId { get; set; }
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}