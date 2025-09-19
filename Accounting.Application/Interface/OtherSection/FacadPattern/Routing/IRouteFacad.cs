using Accounting.Application.Interface.RouteSection.Area.Queries.GetAllAreaWithCityId;
using Accounting.Application.Interface.RouteSection.Route.Commands.DeleteRoute;
using Accounting.Application.Interface.RouteSection.Route.Commands.InsertNewRoute;
using Accounting.Application.Interface.RouteSection.Route.Commands.UpdateRoute;
using Accounting.Application.Interface.RouteSection.Route.Queries.GetAllRoute;
using Accounting.Application.Interface.RouteSection.Route.Queries.GetAllRouteForCombo;
using Accounting.Application.Interface.RouteSection.Route.Queries.GetAllRouteWithAreaId;
using Accounting.Application.Interface.RouteSection.Route.Queries.GetRouteWithId;
using Accounting.Application.Interface.RouteSection.Route.Queries.ViewRouteDetails;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Routing;

public interface IRouteFacad
{
    IInsertNewRouteService insertNewRouteService { get; }
    IGetAllRouteService getAllRouteService { get; }
    IGetAllRouteForComboService getAllRouteForComboService { get; }
    IUpdateRouteService updateRouteService { get; }
    IDeleteRouteService deleteRouteService { get; }
    IGetRouteWithIdService getRouteWithIdService { get; }
    IViewRouteDetailsService viewRouteDetailsService { get; }
    IGetAllRouteWithAreaIdService getAllRouteWithAreaIdService { get; }

}