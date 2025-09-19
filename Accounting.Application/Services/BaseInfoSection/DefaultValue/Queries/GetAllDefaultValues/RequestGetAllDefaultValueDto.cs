using Accounting.Common.Dto;

namespace Accounting.Application.Services.BaseInfoSection.DefaultValue.Queries.GetAllDefaultValues;

public class RequestGetAllDefaultValueDto
{
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}