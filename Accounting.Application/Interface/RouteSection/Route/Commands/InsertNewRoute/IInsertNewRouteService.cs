using Accounting.Application.Services.RouteSection.Route.Commands.InsertNewRoute;
using Accounting.Application.Services.RouteSection.Route.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.RouteSection.Route.Commands.InsertNewRoute;

public interface IInsertNewRouteService
{
    ResultDto<ResultInsertNewRouteDto> InsertNewRoute(NewRouteFrm Request);
}