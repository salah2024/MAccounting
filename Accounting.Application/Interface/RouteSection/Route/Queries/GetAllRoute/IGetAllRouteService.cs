using Accounting.Application.Services.RouteSection.Route.GetAllRoute.Queries;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.RouteSection.Route.Queries.GetAllRoute;

public interface IGetAllRouteService
{
    public ResultDto<List<ResultGetAllRouteDto>> GetAllRoute(RequestGetAllRouteDto Request);

}