using Accounting.Common.Dto;

namespace Accounting.Application.Services.RouteSection.Route.GetAllRoute.Queries;

public class RequestGetAllRouteDto
{
    public Guid AreaId { get; set; }
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}