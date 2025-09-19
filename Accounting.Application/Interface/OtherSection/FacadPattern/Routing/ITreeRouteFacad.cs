using Accounting.Application.Interface.RouteSection.TreeRoute.Commands.DeleteTreeRoute;
using Accounting.Application.Interface.RouteSection.TreeRoute.Commands.InsertNewTreeRoute;
using Accounting.Application.Interface.RouteSection.TreeRoute.Commands.UpdateTreeRoute;
using Accounting.Application.Interface.RouteSection.TreeRoute.Queries.GetAllCountryProvinceCityAreaRoute;
using Accounting.Application.Interface.RouteSection.TreeRoute.Queries.GetCountryProvinceCityAreaRouteWithId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Routing;

public interface ITreeRouteFacad
{
    IGetAllCountryProvinceCityAreaRouteService getAllCountryProvinceCityAreaRouteService { get; }
    IInsertNewTreeRouteService insertNewTreeRouteService { get; }
    IUpdateTreeRouteService updateTreeRouteService { get; }
    IDeleteTreeRouteService deleteTreeRouteService { get; }
    IGetCountryProvinceCityAreaRouteWithIdService getCountryProvinceCityAreaRouteWithIdService { get; }
}