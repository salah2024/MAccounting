using Accounting.Application.Services.RouteSection.Route.Commands.DeleteRoute;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.RouteSection.Route.Commands.DeleteRoute;

public interface IDeleteRouteService
{
    ResultDto DeleteRoute(RequestDeleteRouteDto Request);
}