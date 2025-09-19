using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Setting;
using Accounting.Application.Interface.Setting.Commands;
using Accounting.Application.Interface.Setting.Queries.GetAllAccountingHeadForQuestionSetting;
using Accounting.Application.Interface.Setting.Queries.GetAllQuestionSettingForSetting;
using Accounting.Application.Interface.Setting.Queries.GetAllSettingValues;
using Accounting.Application.Interface.Setting.Queries.GetValueTypeForGetAllQuestionSetting;
using Accounting.Application.Services.Setting.Commands.InsertNewSetting;
using Accounting.Application.Services.Setting.Queries.GetAllAccountingHeadForQuestionSetting;
using Accounting.Application.Services.Setting.Queries.GetAllQuestionSetting;
using Accounting.Application.Services.Setting.Queries.GetAllSettingValues;
using Accounting.Application.Services.Setting.Queries.GetValueTypeForGetAllQuestionSetting;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Setting;

public class SettingFacad(IDataBaseContext context, IAppLogService appLogService, IDateTimeService dateTimeService, 
    IHttpContextAccessor httpContextAccessor, IServiceScopeFactory serviceScopeFactory) : ISettingFacad
{
    private IDataBaseContext _context = context;
    private readonly IAppLogService _appLogService = appLogService;
    private readonly IDateTimeService _dateTimeService = dateTimeService;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IServiceScopeFactory _serviceScopeFactory = serviceScopeFactory;


    private IGetAllQuestionSettingForSettingService _getAllQuestionSettingForSettingService;
    public IGetAllQuestionSettingForSettingService getAllQuestionSettingForSettingService
    {
        get
        {
            return _getAllQuestionSettingForSettingService = _getAllQuestionSettingForSettingService ?? new GetAllQuestionSettingForSettingService(_context, _httpContextAccessor, _dateTimeService);
        }
    }
    private IGetValueTypeForGetAllQuestionSettingService _getValueTypeForGetAllQuestionSettingService;
    public IGetValueTypeForGetAllQuestionSettingService getValueTypeForGetAllQuestionSettingService
    {
        get
        {
            return _getValueTypeForGetAllQuestionSettingService = _getValueTypeForGetAllQuestionSettingService ?? new GetValueTypeForGetAllQuestionSettingService(_context, _appLogService);
        }
    }


    private IGetAllAccountingHeadForQuestionSettingService _getAllAccountingHeadForQuestionSettingService;
    public IGetAllAccountingHeadForQuestionSettingService getAllAccountingHeadForQuestionSettingService
    {
        get
        {
            return _getAllAccountingHeadForQuestionSettingService = _getAllAccountingHeadForQuestionSettingService ?? new GetAllAccountingHeadForQuestionSettingService(_context, _appLogService);
        }
    }

    private IInsertNewSettingService _insertNewSettingService;
    public IInsertNewSettingService insertNewSettingService
    {
        get
        {
            return _insertNewSettingService = _insertNewSettingService ?? new InsertNewSettingService(_context, _dateTimeService, _httpContextAccessor, _serviceScopeFactory);
        }
    }

    private IGetAllSettingValuesService _getAllSettingValuesService;
    public IGetAllSettingValuesService getAllSettingValuesService
    {
        get
        {
            return _getAllSettingValuesService = _getAllSettingValuesService ?? new GetAllSettingValuesService(_context, _appLogService);
        }
    }
}