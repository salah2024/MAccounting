using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Routing;
using Accounting.Application.Interface.RouteSection.ProvinceCity.Commands.ChangeProvinceCityPriority;
using Accounting.Application.Interface.RouteSection.ProvinceCity.Commands.DeleteProvinceCity;
using Accounting.Application.Interface.RouteSection.ProvinceCity.Commands.InsertProvinceCity;
using Accounting.Application.Interface.RouteSection.ProvinceCity.Commands.UpdateProvinceCity;
using Accounting.Application.Interface.RouteSection.ProvinceCity.Queries.GetAllCityWithProvinceId;
using Accounting.Application.Interface.RouteSection.ProvinceCity.Queries.GetAllCountries;
using Accounting.Application.Interface.RouteSection.ProvinceCity.Queries.GetAllCountryProvinceCityForCombo;
using Accounting.Application.Interface.RouteSection.ProvinceCity.Queries.GetAllProvinceCity;
using Accounting.Application.Interface.RouteSection.ProvinceCity.Queries.GetAllProvinceWithCountryId;
using Accounting.Application.Interface.RouteSection.ProvinceCity.Queries.GetCountriesProvincesCitiesInTree;
using Accounting.Application.Interface.RouteSection.ProvinceCity.Queries.GetProvinceCityWithId;
using Accounting.Application.Interface.RouteSection.ProvinceCity.Queries.ViewProvinceCityDetails;
using Accounting.Application.Services.RouteSection.ProvinceCity.Commands.ChangeProvinceCityPriority;
using Accounting.Application.Services.RouteSection.ProvinceCity.Commands.DeleteProvinceCity;
using Accounting.Application.Services.RouteSection.ProvinceCity.Commands.InsertNewProvinceCity;
using Accounting.Application.Services.RouteSection.ProvinceCity.Commands.UpdateProvinceCity;
using Accounting.Application.Services.RouteSection.ProvinceCity.Queries.GetAllCityWithProvinceId;
using Accounting.Application.Services.RouteSection.ProvinceCity.Queries.GetAllCountries;
using Accounting.Application.Services.RouteSection.ProvinceCity.Queries.GetAllCountryProvinceCityForCombo;
using Accounting.Application.Services.RouteSection.ProvinceCity.Queries.GetAllProvinceCity;
using Accounting.Application.Services.RouteSection.ProvinceCity.Queries.GetAllProvinceWithCountryId;
using Accounting.Application.Services.RouteSection.ProvinceCity.Queries.GetCountriesProvincesCitiesInTree;
using Accounting.Application.Services.RouteSection.ProvinceCity.Queries.GetProvinceCityWithId;
using Accounting.Application.Services.RouteSection.ProvinceCity.Queries.ViewProvinceCityDetails;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Routing;

public class ProvinceCityFacad : IProvinceCityFacad
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    public ProvinceCityFacad(IDataBaseContext context, IAppLogService appLogService, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _appLogService = appLogService;
        _httpContextAccessor = httpContextAccessor;
    }

    private IInsertNewProvinceCityService? _insertNewProvinceCityService;
    public IInsertNewProvinceCityService InsertNewProvinceCityService
    {
        get
        {
            return _insertNewProvinceCityService ??= new InsertNewProvinceCityService(_context);
        }
    }

    private IGetAllProvinceCityService _getAllProvinceCityService;
    public IGetAllProvinceCityService getAllProvinceCityService
    {
        get
        {
            return _getAllProvinceCityService ?? new GetAllProvinceCityService(_context, _appLogService);
        }
    }

    private IChangeProvinceCityPriorityService _changeProvinceCityPriorityService;
    public IChangeProvinceCityPriorityService changeProvinceCityPriorityService
    {
        get
        {
            return _changeProvinceCityPriorityService ?? new ChangeProvinceCityPriorityService(_context, _appLogService);
        }
    }

    private IGetAllCountryProvinceCityForComboService _getAllCountryOrProvinceForCombo;
    public IGetAllCountryProvinceCityForComboService getAllCountryOrProvinceForCombo
    {
        get
        {
            return _getAllCountryOrProvinceForCombo ?? new GetAllCountryProvinceCityForComboService(_context, _appLogService);
        }
    }

    private IUpdateProvinceCityService _updateProvinceCityService;
    public IUpdateProvinceCityService updateProvinceCityService
    {
        get
        {
            return _updateProvinceCityService = _updateProvinceCityService ?? new UpdateProvinceCityService(_context, _appLogService);
        }
    }

    private IDeleteProvinceCityService _deleteProvinceCityService;
    public IDeleteProvinceCityService deleteProvinceCityService
    {
        get
        {
            return _deleteProvinceCityService = _deleteProvinceCityService ?? new DeleteProvinceCityService(_context, _appLogService);
        }
    }

    private IGetProvinceCityWithIdService _getProvinceCityWithIdService;
    public IGetProvinceCityWithIdService getProvinceCityWithIdService
    {
        get
        {
            return _getProvinceCityWithIdService = _getProvinceCityWithIdService ?? new GetProvinceCityWithIdService(_context, _appLogService);
        }
    }

    private IViewProvinceCityDetailsService? _viewProvinceCityDetailsService;
    public IViewProvinceCityDetailsService viewProvinceCityDetailsService
    {
        get
        {
            // return _viewProvinceCityDetailsService = _viewProvinceCityDetailsService ?? new ViewProvinceCityDetailsService(_context, _appLogService);
            return _viewProvinceCityDetailsService ??= new ViewProvinceCityDetailsService(_context, _appLogService);
        }
    }

    private IGetCountriesProvincesCitiesInTreeService? _getCountriesProvincesCitiesInTreeService;
    public IGetCountriesProvincesCitiesInTreeService GetCountriesProvincesCitiesInTreeService
    {
        get
        {
            return _getCountriesProvincesCitiesInTreeService ??= new GetCountriesProvincesCitiesInTreeService(_context);
        }
    }

    private IGetAllCountriesService _getAllCountriesService;
    public IGetAllCountriesService getAllCountriesService
    {
        get
        {
            return _getAllCountriesService = _getAllCountriesService ?? new GetAllCountriesService(_context, _httpContextAccessor);
        }
    }

    private IGetAllProvinceWithCountryIdService _getAllProvinceWithCountryIdService;
    public IGetAllProvinceWithCountryIdService getAllProvinceWithCountryIdService
    {
        get
        {
            return _getAllProvinceWithCountryIdService = _getAllProvinceWithCountryIdService ??
                                                         new GetAllProvinceWithCountryIdService(_context,
                                                             _httpContextAccessor);
        }
    }

    private IGetAllCityWithProvinceIdService _getAllCityWithProvinceIdService;
    public IGetAllCityWithProvinceIdService getAllCityWithProvinceIdService
    {
        get
        {
            return _getAllCityWithProvinceIdService = _getAllCityWithProvinceIdService ??
                                                      new GetAllCityWithProvinceIdService(_context,
                                                          _httpContextAccessor);
        }
    }
}