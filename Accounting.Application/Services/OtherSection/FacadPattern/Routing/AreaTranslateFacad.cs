using Accounting.Application.Interface.OtherSection.FacadPattern.Routing;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.RouteSection.AreaTranslate.Commands.DeleteAreaTranslate;
using Accounting.Application.Interface.RouteSection.AreaTranslate.Commands.InsertAreaTranslate;
using Accounting.Application.Interface.RouteSection.AreaTranslate.Commands.UpdateAreaTranslate;
using Accounting.Application.Interface.RouteSection.AreaTranslate.Queries.GetAllAreaTranslate;
using Accounting.Application.Interface.RouteSection.AreaTranslate.Queries.GetAllLanguageForAreaTranslate;
using Accounting.Application.Interface.RouteSection.AreaTranslate.Queries.GetAreaTranslateWithId;
using Accounting.Application.Services.RouteSection.AreaTranslate.Commands.DeleteAreaTranslate;
using Accounting.Application.Services.RouteSection.AreaTranslate.Commands.InsertAreaTranslate;
using Accounting.Application.Services.RouteSection.AreaTranslate.Commands.UpdateAreaTranslate;
using Accounting.Application.Services.RouteSection.AreaTranslate.Queries.GetAllAreaTranslate;
using Accounting.Application.Services.RouteSection.AreaTranslate.Queries.GetAllLanguageForAreaTranslate;
using Accounting.Application.Services.RouteSection.AreaTranslate.Queries.GetAreaTranslateWithId;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Routing;

public class AreaTranslateFacad: IAreaTranslateFacad
{
    private IDataBaseContext _context;

    public AreaTranslateFacad(IDataBaseContext context)
    {
        _context = context;
    }

    private IInsertAreaTranslateService _insertAreaTranslateService;

    public IInsertAreaTranslateService insertAreaTranslateService
    {
        get
        {
            return _insertAreaTranslateService =
                _insertAreaTranslateService ?? new InsertAreaTranslateService(_context);
        }
    }

    private IUpdateAreaTranslateService _updateAreaTranslateService;

    public IUpdateAreaTranslateService updateAreaTranslateService
    {
        get
        {
            return _updateAreaTranslateService =
                _updateAreaTranslateService ?? new UpdateAreaTranslateService(_context);
        }
    }

    private IDeleteAreaTranslateService _deleteAreaTranslateService;

    public IDeleteAreaTranslateService deleteAreaTranslateService
    {
        get
        {
            return _deleteAreaTranslateService =
                _deleteAreaTranslateService ?? new DeleteAreaTranslateService(_context);
        }
    }

    private IGetAllAreaTranslateService _getAllAreaTranslateService;

    public IGetAllAreaTranslateService getAllAreaTranslateService
    {
        get
        {
            return _getAllAreaTranslateService =
                _getAllAreaTranslateService = _getAllAreaTranslateService ?? new GetAllAreaTranslateService(_context);
        }
    }

    private IGetAllLanguageForAreaTranslateService _getAllLanguageForAreaTranslateService;

    public IGetAllLanguageForAreaTranslateService getAllLanguageForAreaTranslateService
    {
        get
        {
            return _getAllLanguageForAreaTranslateService = _getAllLanguageForAreaTranslateService ??
                                                            new GetAllLanguageForAreaTranslateService(_context);
        }
    }

    private IGetAreaTranslateWithIdService _getAreaTranslateWithIdService;

    public IGetAreaTranslateWithIdService getAreaTranslateWithIdService
    {
        get
        {
            return _getAreaTranslateWithIdService =
                _getAreaTranslateWithIdService ?? new GetAreaTranslateWithIdService(_context);
        }
    }

}