using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Routing;
using Accounting.Application.Interface.RouteSection.Area.Queries.GetAllAreaWithCityId;
using Accounting.Application.Interface.RouteSection.Route.Commands.DeleteRoute;
using Accounting.Application.Interface.RouteSection.Route.Commands.InsertNewRoute;
using Accounting.Application.Interface.RouteSection.Route.Commands.UpdateRoute;
using Accounting.Application.Interface.RouteSection.Route.Queries.GetAllRoute;
using Accounting.Application.Interface.RouteSection.Route.Queries.GetAllRouteForCombo;
using Accounting.Application.Interface.RouteSection.Route.Queries.GetAllRouteWithAreaId;
using Accounting.Application.Interface.RouteSection.Route.Queries.GetRouteWithId;
using Accounting.Application.Interface.RouteSection.Route.Queries.ViewRouteDetails;
using Accounting.Application.Services.RouteSection.Route.Commands.DeleteRoute;
using Accounting.Application.Services.RouteSection.Route.Commands.InsertNewRoute;
using Accounting.Application.Services.RouteSection.Route.Commands.UpdateRoute;
using Accounting.Application.Services.RouteSection.Route.GetAllRoute.Queries;
using Accounting.Application.Services.RouteSection.Route.Queries.GetAllRouteForCombo;
using Accounting.Application.Services.RouteSection.Route.Queries.GetAllRouteWithAreaId;
using Accounting.Application.Services.RouteSection.Route.Queries.GetRouteWithId;
using Accounting.Application.Services.RouteSection.Route.Queries.ViewRouteDetails;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Routing;

public class RouteFacad : IRouteFacad
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    private readonly IHttpContextAccessor _httpContextAccessore;
    public RouteFacad(IDataBaseContext context, IAppLogService appLogService, IHttpContextAccessor httpContextAccessore)
    {
        _context = context;
        _appLogService = appLogService;
        _httpContextAccessore = httpContextAccessore;
    }

    private IInsertNewRouteService _insertNewRouteService;
    public IInsertNewRouteService insertNewRouteService
    {
        get
        {
            return _insertNewRouteService = _insertNewRouteService ?? new InsertNewRouteService(_context, _appLogService);
        }
    }

    private IGetAllRouteService _getAllRouteService;
    public IGetAllRouteService getAllRouteService
    {
        get
        {
            return _getAllRouteService = _getAllRouteService ?? new GetAllRouteService(_context,_httpContextAccessore);
        }
    }

    private IGetAllRouteForComboService _getAllRouteForComboService;
    public IGetAllRouteForComboService getAllRouteForComboService
    {
        get
        {
            return _getAllRouteForComboService = _getAllRouteForComboService ?? new GetAllRouteForComboService(_context, _appLogService);
        }
    }

    private IUpdateRouteService _updateRouteService;
    public IUpdateRouteService updateRouteService
    {
        get
        {
            return _updateRouteService = _updateRouteService ?? new UpdateRouteService(_context, _appLogService);
        }
    }

    private IDeleteRouteService _deleteRouteService;
    public IDeleteRouteService deleteRouteService
    {
        get
        {
            return _deleteRouteService = _deleteRouteService ?? new DeleteRouteService(_context, _appLogService);
        }
    }

    private IGetRouteWithIdService _getRouteWithIdService;
    public IGetRouteWithIdService getRouteWithIdService
    {
        get
        {
            return _getRouteWithIdService = _getRouteWithIdService ?? new GetRouteWithIdService(_context, _appLogService);
        }
    }

    private IViewRouteDetailsService _viewRouteDetailsService;
    public IViewRouteDetailsService viewRouteDetailsService
    {
        get
        {
            return _viewRouteDetailsService = _viewRouteDetailsService ?? new ViewRouteDetailsService(_context, _appLogService);
        }
    }

    private IGetAllRouteWithAreaIdService _getAllRouteWithAreaIdService;
    public IGetAllRouteWithAreaIdService getAllRouteWithAreaIdService
    {
        get
        {
            return _getAllRouteWithAreaIdService = _getAllRouteWithAreaIdService ??
                                                   new GetAllRouteWithAreaIdService(_context, _httpContextAccessore);
        }
    }
}