using Accounting.Application.Interface.RouteSection.Area.Commands.DeleteArea;
using Accounting.Application.Interface.RouteSection.Area.Commands.InsertNewArea;
using Accounting.Application.Interface.RouteSection.Area.Commands.UpdateArea;
using Accounting.Application.Interface.RouteSection.Area.Queries.GetAllArea;
using Accounting.Application.Interface.RouteSection.Area.Queries.GetAllAreaForCombo;
using Accounting.Application.Interface.RouteSection.Area.Queries.GetAllAreaWithCityId;
using Accounting.Application.Interface.RouteSection.Area.Queries.GetAreaWithId;
using Accounting.Application.Interface.RouteSection.Area.Queries.ViewAreaDetails;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Routing;

public interface IAreaFacad
{
    IInsertNewAreaService insertNewAreaService { get; }
    IGetAllAreaService getAllAreaService { get; }
    IGetAllAreaForComboService getAllAreaForComboService { get; }
    IUpdateAreaService updateAreaService { get; }
    IDeleteAreaService deleteAreaService { get; }
    IGetAreaWithIdService getAreaWithIdService { get; }
    IViewAreaDetailsService viewAreaDetailsService { get; }

    IGetAllAreaWithCityIdService getAllAreaWithCityIdService { get; }
}