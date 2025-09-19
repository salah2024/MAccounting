using Accounting.Application.Interface.RouteSection.Area.Commands.DeleteArea;
using Accounting.Application.Interface.RouteSection.Area.Commands.InsertNewArea;
using Accounting.Application.Interface.RouteSection.Area.Commands.UpdateArea;
using Accounting.Application.Interface.RouteSection.Area.Queries.GetAllArea;
using Accounting.Application.Interface.RouteSection.Area.Queries.GetAllAreaForCombo;
using Accounting.Application.Interface.RouteSection.Area.Queries.GetAreaWithId;
using Accounting.Application.Interface.RouteSection.Area.Queries.ViewAreaDetails;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.RouteSection.Area.Commands.DeleteArea;
using Accounting.Application.Services.RouteSection.Area.Commands.InsertNewArea;
using Accounting.Application.Services.RouteSection.Area.Commands.UpdateArea;
using Accounting.Application.Services.RouteSection.Area.GetAllArea.Queries;
using Accounting.Application.Services.RouteSection.Area.Queries.GetAllAreaForCombo;
using Accounting.Application.Services.RouteSection.Area.Queries.GetAreaWithId;
using Accounting.Application.Services.RouteSection.Area.Queries.ViewAreaDetails;
using DbLogger.Core.Application;
using Accounting.Application.Interface.OtherSection.FacadPattern.Routing;
using Accounting.Application.Interface.RouteSection.Area.Queries.GetAllAreaWithCityId;
using Accounting.Application.Services.RouteSection.Area.Queries.GetAllAreaWithCityId;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Routing;

public class AreaFacad : IAreaFacad
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    public AreaFacad(IDataBaseContext context, IAppLogService appLogService, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _appLogService = appLogService;
        _httpContextAccessor = httpContextAccessor;
    }

    private IInsertNewAreaService _insertNewAreaService;
    public IInsertNewAreaService insertNewAreaService
    {
        get
        {
            return _insertNewAreaService = _insertNewAreaService ?? new InsertNewAreaService(_context, _appLogService);
        }
    }

    private IGetAllAreaService _getAllAreaService;
    public IGetAllAreaService getAllAreaService
    {
        get
        {
            return _getAllAreaService = _getAllAreaService ?? new GetAllAreaService(_context, _appLogService);
        }
    }

    private IGetAllAreaForComboService _getAllAreaForComboService;
    public IGetAllAreaForComboService getAllAreaForComboService
    {
        get
        {
            return _getAllAreaForComboService = _getAllAreaForComboService ?? new GetAllAreaForComboService(_context, _appLogService);
        }
    }

    private IUpdateAreaService _updateAreaService;
    public IUpdateAreaService updateAreaService
    {
        get
        {
            return _updateAreaService = _updateAreaService ?? new UpdateAreaService(_context, _appLogService);
        }
    }

    private IDeleteAreaService _deleteAreaService;
    public IDeleteAreaService deleteAreaService
    {
        get
        {
            return _deleteAreaService = _deleteAreaService ?? new DeleteAreaService(_context, _appLogService);
        }
    }

    private IGetAreaWithIdService _getAreaWithIdService;
    public IGetAreaWithIdService getAreaWithIdService
    {
        get
        {
            return _getAreaWithIdService = _getAreaWithIdService ?? new GetAreaWithIdService(_context, _appLogService);
        }
    }

    private IViewAreaDetailsService _viewAreaDetailsService;
    public IViewAreaDetailsService viewAreaDetailsService
    {
        get
        {
            return _viewAreaDetailsService = _viewAreaDetailsService ?? new ViewAreaDetailsService(_context, _appLogService);
        }
    }

    private IGetAllAreaWithCityIdService _getAllAreaWithCityIdService;
    public IGetAllAreaWithCityIdService getAllAreaWithCityIdService
    {
        get
        {
            return _getAllAreaWithCityIdService = _getAllAreaWithCityIdService ??
                                                  new GetAllAreaWithCityIdService(_context, _httpContextAccessor);
        }
    }
}