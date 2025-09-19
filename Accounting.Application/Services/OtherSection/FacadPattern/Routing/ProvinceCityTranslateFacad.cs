using Accounting.Application.Interface.OtherSection.FacadPattern.Routing;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.RouteSection.ProvinceCityTranslate.Commands.DeleteProvinceCityTranslate;
using Accounting.Application.Interface.RouteSection.ProvinceCityTranslate.Commands.InsertProvinceCityTranslate;
using Accounting.Application.Interface.RouteSection.ProvinceCityTranslate.Commands.UpdateProvinceCityTranslate;
using Accounting.Application.Interface.RouteSection.ProvinceCityTranslate.Queries.GetAllLanguageForProvinceCityTranslate;
using Accounting.Application.Interface.RouteSection.ProvinceCityTranslate.Queries.GetAllProvinceCityTranslate;
using Accounting.Application.Interface.RouteSection.ProvinceCityTranslate.Queries.GetProvinceCityTranslateWithId;
using Accounting.Application.Services.RouteSection.ProvinceCityTranslate.Commands.DeleteProvinceCityTranslate;
using Accounting.Application.Services.RouteSection.ProvinceCityTranslate.Commands.InsertProvinceCityTranslate;
using Accounting.Application.Services.RouteSection.ProvinceCityTranslate.Commands.UpdateProvinceCityTranslate;
using Accounting.Application.Services.RouteSection.ProvinceCityTranslate.Queries.GetAllLanguageForProvinceCityTranslate;
using Accounting.Application.Services.RouteSection.ProvinceCityTranslate.Queries.GetAllProvinceCityTranslate;
using Accounting.Application.Services.RouteSection.ProvinceCityTranslate.Queries.GetProvinceCityTranslateWithId;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Routing;

public class ProvinceCityTranslateFacad: IProvinceCityTranslateFacad
{
    private IDataBaseContext _context;

    public ProvinceCityTranslateFacad(IDataBaseContext context)
    {
        _context = context;
    }

    private IInsertProvinceCityTranslateService _insertProvinceCityTranslateService;

    public IInsertProvinceCityTranslateService insertProvinceCityTranslateService
    {
        get
        {
            return _insertProvinceCityTranslateService = _insertProvinceCityTranslateService ??
                                                         new InsertProvinceCityTranslateService(_context);
        }
    }

    private IUpdateProvinceCityTranslateService _updateProvinceCityTranslateService;

    public IUpdateProvinceCityTranslateService updateProvinceCityTranslateService
    {
        get
        {
            return _updateProvinceCityTranslateService = _updateProvinceCityTranslateService ??
                                                         new UpdateProvinceCityTranslateService(_context);
        }
    }

    private IDeleteProvinceCityTranslateService _deleteProvinceCityTranslateService;

    public IDeleteProvinceCityTranslateService deleteProvinceCityTranslateService
    {
        get
        {
            return _deleteProvinceCityTranslateService = _deleteProvinceCityTranslateService ??
                                                         new DeleteProvinceCityTranslateService(_context);
        }
    }

    private IGetAllLanguageForProvinceCityTranslateService _getAllLanguageForProvinceCityTranslateService;

    public IGetAllLanguageForProvinceCityTranslateService getAllLanguageForProvinceCityTranslateService
    {
        get
        {
            return _getAllLanguageForProvinceCityTranslateService =
                _getAllLanguageForProvinceCityTranslateService ??
                new GetAllLanguageForProvinceCityTranslateService(_context);
        }
    }

    private IGetAllProvinceCityTranslateService _getAllProvinceCityTranslateService;

    public IGetAllProvinceCityTranslateService getAllProvinceCityTranslateService
    {
        get
        {
            return _getAllProvinceCityTranslateService = _getAllProvinceCityTranslateService ??
                                                         new GetAllProvinceCityTranslateService(_context);
        }
    }

    private IGetProvinceCityTranslateWithIdService _getProvinceCityTranslateWithIdService;

    public IGetProvinceCityTranslateWithIdService getProvinceCityTranslateWithIdService
    {
        get
        {
            return _getProvinceCityTranslateWithIdService = _getProvinceCityTranslateWithIdService ??
                                                            new GetProvinceCityTranslateWithIdService(_context);
        }
    }
}