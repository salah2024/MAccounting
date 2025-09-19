using Accounting.Common.Dto;

namespace Accounting.Application.Services.VisitorSection.Visitor.Queries.GetAllVisitors;

public class RequestGetAllVisitorsDto
{
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }

}