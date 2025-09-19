using Accounting.Common.Dto;

namespace Accounting.Application.Services.ProductSection.Brand.Queries.GetAllBrand;

public class RequestGetAllBrandDto
{
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}