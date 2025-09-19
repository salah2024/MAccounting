using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Routing;
using Accounting.Application.Interface.RouteSection.TreeRoute.Commands.DeleteTreeRoute;
using Accounting.Application.Interface.RouteSection.TreeRoute.Commands.InsertNewTreeRoute;
using Accounting.Application.Interface.RouteSection.TreeRoute.Commands.UpdateTreeRoute;
using Accounting.Application.Interface.RouteSection.TreeRoute.Queries.GetAllCountryProvinceCityAreaRoute;
using Accounting.Application.Interface.RouteSection.TreeRoute.Queries.GetCountryProvinceCityAreaRouteWithId;
using Accounting.Application.Services.RouteSection.TreeRoute.Commands.DeleteTreeRoute;
using Accounting.Application.Services.RouteSection.TreeRoute.Commands.InsertNewTreeRoute;
using Accounting.Application.Services.RouteSection.TreeRoute.Commands.UpdateTreeRoute;
using Accounting.Application.Services.RouteSection.TreeRoute.Queries.GetAllCountryProvinceCityAreaRoute;
using Accounting.Application.Services.RouteSection.TreeRoute.Queries.GetCountryProvinceCityAreaRouteWithId;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Routing;

public class TreeRouteFacad: ITreeRouteFacad
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    public TreeRouteFacad(
        IDataBaseContext context,
        IAppLogService appLogService,
        IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _appLogService = appLogService;
        _httpContextAccessor = httpContextAccessor;
    }

    private IGetAllCountryProvinceCityAreaRouteService? _getAllCountryProvinceCityAreaRouteService;
    public IGetAllCountryProvinceCityAreaRouteService getAllCountryProvinceCityAreaRouteService
    {
        get
        {
            return _getAllCountryProvinceCityAreaRouteService ??= new GetAllCountryProvinceCityAreaRouteService(_context, _httpContextAccessor);
        }
    }

    private IInsertNewTreeRouteService _insertNewTreeRouteService;
    public IInsertNewTreeRouteService insertNewTreeRouteService
    {
        get
        {
            return _insertNewTreeRouteService = _insertNewTreeRouteService ?? new InsertNewTreeRouteService(_context, _appLogService);
        }
    }

    private IUpdateTreeRouteService _updateTreeRouteService;
    public IUpdateTreeRouteService updateTreeRouteService
    {
        get
        {
            return _updateTreeRouteService = _updateTreeRouteService ?? new UpdateTreeRouteService(_context, _appLogService);
        }
    }

    private IDeleteTreeRouteService _deleteTreeRouteService;
    public IDeleteTreeRouteService deleteTreeRouteService
    {
        get
        {
            return _deleteTreeRouteService = _deleteTreeRouteService ?? new DeleteTreeRouteService(_context, _appLogService);
        }
    }

    private IGetCountryProvinceCityAreaRouteWithIdService _getCountryProvinceCityAreaRouteWithIdService;
    public IGetCountryProvinceCityAreaRouteWithIdService getCountryProvinceCityAreaRouteWithIdService
    {
        get
        {
            return _getCountryProvinceCityAreaRouteWithIdService = _getCountryProvinceCityAreaRouteWithIdService ?? new GetCountryProvinceCityAreaRouteWithIdService(_context, _appLogService);
        }
    }
}