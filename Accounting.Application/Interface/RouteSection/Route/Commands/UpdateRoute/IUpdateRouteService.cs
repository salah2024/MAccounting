using Accounting.Application.Services.RouteSection.Route.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.RouteSection.Route.Commands.UpdateRoute;

public interface IUpdateRouteService
{
    public ResultDto UpdateRoute(UpdateRouteFrm Request);
}