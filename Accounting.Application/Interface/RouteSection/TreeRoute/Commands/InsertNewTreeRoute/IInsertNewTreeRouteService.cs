using Accounting.Application.Services.RouteSection.TreeRoute.Commands.InsertNewTreeRoute;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.RouteSection.TreeRoute.Commands.InsertNewTreeRoute;

public interface IInsertNewTreeRouteService
{
    ResultDto InsertNewTreeRoute(InsertNewTreeRouteDto request);
}