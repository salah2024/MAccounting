using Accounting.Application.Interface.OtherSection.FacadPattern.Routing;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.RouteSection.RouteTranslate.Commands.DaleteRouteTranslate;
using Accounting.Application.Interface.RouteSection.RouteTranslate.Commands.InsertRouteTranslate;
using Accounting.Application.Interface.RouteSection.RouteTranslate.Commands.UpdateRouteTranslate;
using Accounting.Application.Interface.RouteSection.RouteTranslate.Queries.GetAllLanguageForRouteTranslate;
using Accounting.Application.Interface.RouteSection.RouteTranslate.Queries.GetAllRouteTranslate;
using Accounting.Application.Interface.RouteSection.RouteTranslate.Queries.GetRouteTranslateWithId;
using Accounting.Application.Services.RouteSection.RouteTranslate.Commands.DaleteRouteTranslate;
using Accounting.Application.Services.RouteSection.RouteTranslate.Commands.InsertRouteTranslate;
using Accounting.Application.Services.RouteSection.RouteTranslate.Commands.UpdateRouteTranslate;
using Accounting.Application.Services.RouteSection.RouteTranslate.Queries.GetAllLanguageForRouteTranslate;
using Accounting.Application.Services.RouteSection.RouteTranslate.Queries.GetAllRouteTranslate;
using Accounting.Application.Services.RouteSection.RouteTranslate.Queries.GetRouteTranslateWithId;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Routing;

public class RouteTranslateFacad: IRouteTranslateFacad
{
    private IDataBaseContext _context;

    public RouteTranslateFacad(IDataBaseContext context)
    {
        _context = context;
    }
    private IInsertRouteTranslateService _insertRouteTranslateService;

    public IInsertRouteTranslateService insertRouteTranslateService
    {
        get
        {
            return _insertRouteTranslateService =
                _insertRouteTranslateService ?? new InsertRouteTranslateService(_context);
        }
    }

    private IUpdateRouteTranslateService _updateRouteTranslateService;

    public IUpdateRouteTranslateService updateRouteTranslateService
    {
        get
        {
            return _updateRouteTranslateService =
                _updateRouteTranslateService ?? new UpdateRouteTranslateService(_context);
        }
    }

    private IDeleteRouteTranslateService _deleteRouteTranslateService;

    public IDeleteRouteTranslateService deleteRouteTranslateService
    {
        get
        {
            return _deleteRouteTranslateService =
                _deleteRouteTranslateService ?? new DeleteRouteTranslateService(_context);
        }
    }

    private IGetAllLanguageForRouteTranslateService _getAllLanguageForRouteTranslateService;

    public IGetAllLanguageForRouteTranslateService getAllLanguageForRouteTranslateService
    {
        get
        {
            return _getAllLanguageForRouteTranslateService = _getAllLanguageForRouteTranslateService ??
                                                             new GetAllLanguageForRouteTranslateService(_context);
        }
    }

    private IGetAllRouteTranslateService _getAllRouteTranslateService;

    public IGetAllRouteTranslateService getAllRouteTranslateService
    {
        get
        {
            return _getAllRouteTranslateService =
                _getAllRouteTranslateService ?? new GetAllRouteTranslateService(_context);
        }
    }

    private IGetRouteTranslateWithIdService _getRouteTranslateWithIdService;

    public IGetRouteTranslateWithIdService getRouteTranslateWithIdService
    {
        get
        {
            return _getRouteTranslateWithIdService =
                _getRouteTranslateWithIdService ?? new GetRouteTranslateWithIdService(_context);
        }
    }
}