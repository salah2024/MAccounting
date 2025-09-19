using Accounting.Common.Dto;

namespace Accounting.Application.Services.DocumentSection.AccountGroup.Queries.GetAllAccountGroup;

public class RequestGetAllAccountGroupDto
{
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}