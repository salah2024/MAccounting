using Accounting.Common.Dto;

namespace Accounting.Application.Services.ProductSection.Property.Queries.GetAllPropertyWithSubProperties;

public class RequestGetAllPropertyWithSubPropertiesDto
{
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}