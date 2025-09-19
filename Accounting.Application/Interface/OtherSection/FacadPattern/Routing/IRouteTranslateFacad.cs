using Accounting.Application.Interface.RouteSection.RouteTranslate.Commands.DaleteRouteTranslate;
using Accounting.Application.Interface.RouteSection.RouteTranslate.Commands.InsertRouteTranslate;
using Accounting.Application.Interface.RouteSection.RouteTranslate.Commands.UpdateRouteTranslate;
using Accounting.Application.Interface.RouteSection.RouteTranslate.Queries.GetAllLanguageForRouteTranslate;
using Accounting.Application.Interface.RouteSection.RouteTranslate.Queries.GetAllRouteTranslate;
using Accounting.Application.Interface.RouteSection.RouteTranslate.Queries.GetRouteTranslateWithId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Routing;

public interface IRouteTranslateFacad
{
    IInsertRouteTranslateService insertRouteTranslateService { get; }

    IUpdateRouteTranslateService updateRouteTranslateService { get; }

    IDeleteRouteTranslateService deleteRouteTranslateService { get; }

    IGetAllLanguageForRouteTranslateService getAllLanguageForRouteTranslateService { get; }

    IGetAllRouteTranslateService getAllRouteTranslateService { get; }

    IGetRouteTranslateWithIdService getRouteTranslateWithIdService { get; }
}