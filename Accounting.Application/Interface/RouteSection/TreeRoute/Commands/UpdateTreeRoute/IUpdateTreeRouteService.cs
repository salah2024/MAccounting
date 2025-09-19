using Accounting.Application.Services.RouteSection.TreeRoute.Commands.UpdateTreeRoute;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.RouteSection.TreeRoute.Commands.UpdateTreeRoute;

public interface IUpdateTreeRouteService
{
    ResultDto UpdateTreeRoute(UpdateTreeRouteDto Request);
}