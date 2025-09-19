using Accounting.Application.Services.RouteSection.TreeRoute.Commands.DeleteTreeRoute;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.RouteSection.TreeRoute.Commands.DeleteTreeRoute;

public interface IDeleteTreeRouteService
{
    ResultDto DeleteTreeRoute(RequestDeleteTreeRouteDto Request);
}