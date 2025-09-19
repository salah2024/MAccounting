using Accounting.Common.Dto;

namespace Accounting.Application.Services.ProductSection.SubProperty.Queries.GetAllSubProperty;

public class RequestGetAllSubPropertiesDto
{
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}