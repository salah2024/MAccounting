using Accounting.Common.Dto;

namespace Accounting.Application.Services.DistributeSection.Circular.Queries.GetAllCircular;

public class RequestGetAllCircularDto
{
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}
