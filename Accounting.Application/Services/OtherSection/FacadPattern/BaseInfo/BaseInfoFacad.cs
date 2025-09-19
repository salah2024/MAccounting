using Accounting.Application.Interface.Application.Users.Commands;
using Accounting.Application.Interface.BaseInfoSection.BaseInfo.Commands.DeleteBaseInfo;
using Accounting.Application.Interface.BaseInfoSection.BaseInfo.Commands.InsertNewBaseInfo;
using Accounting.Application.Interface.BaseInfoSection.BaseInfo.Commands.UpdateBaseInfo;
using Accounting.Application.Interface.BaseInfoSection.BaseInfo.Queries.GetAllBaseInfo;
using Accounting.Application.Interface.BaseInfoSection.BaseInfo.Queries.GetAllBaseInfoForCombo;
using Accounting.Application.Interface.BaseInfoSection.BaseInfo.Queries.GetAllBaseInfoWithBaseInfoTypeName;
using Accounting.Application.Interface.BaseInfoSection.BaseInfo.Queries.GetAllClasses;
using Accounting.Application.Interface.BaseInfoSection.BaseInfo.Queries.GetAllUnitsInDictionary;
using Accounting.Application.Interface.BaseInfoSection.BaseInfo.Queries.GetBaseInfoForDetails;
using Accounting.Application.Interface.BaseInfoSection.BaseInfo.Queries.GetBaseInfoWithId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Services.Application.Users.Commands.AddPhoneNumberToUser;
using Accounting.Application.Services.BaseInfoSection.BaseInfo.Commands.DeleteBaseInfo;
using Accounting.Application.Services.BaseInfoSection.BaseInfo.Commands.InsertNewBaseInfo;
using Accounting.Application.Services.BaseInfoSection.BaseInfo.Commands.UpdateBaseInfo;
using Accounting.Application.Services.BaseInfoSection.BaseInfo.Queries.GetAllBaseInfo;
using Accounting.Application.Services.BaseInfoSection.BaseInfo.Queries.GetAllBaseInfoForCombo;
using Accounting.Application.Services.BaseInfoSection.BaseInfo.Queries.GetAllBaseInfoWithBaseInfoTypeName;
using Accounting.Application.Services.BaseInfoSection.BaseInfo.Queries.GetAllClasses;
using Accounting.Application.Services.BaseInfoSection.BaseInfo.Queries.GetAllUnitsInDictionary;
using Accounting.Application.Services.BaseInfoSection.BaseInfo.Queries.GetBaseInfoForDetails;
using Accounting.Application.Services.BaseInfoSection.BaseInfo.Queries.GetBaseInfoWithId;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.BaseInfo;

public class BaseInfoFacad : IBaseInfoFacad
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    public BaseInfoFacad(
        IDataBaseContext context,
        IAppLogService appLogService,
        IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _appLogService = appLogService;
        _httpContextAccessor = httpContextAccessor;
    }

    private IInsertNewBaseInfoService _insertNewBaseInfoService;
    public IInsertNewBaseInfoService insertNewBaseInfoService
    {
        get
        {
            return _insertNewBaseInfoService = _insertNewBaseInfoService ?? new InsertNewBaseInfoService(_context, _appLogService);
        }
    }

    private IUpdateBaseInfoService _updateBaseInfoService;
    public IUpdateBaseInfoService updateBaseInfoService
    {
        get
        {
            return _updateBaseInfoService = _updateBaseInfoService ?? new UpdateBaseInfoService(_context, _appLogService);
        }
    }

    private IDeleteBaseInfoService _deleteBaseInfoService;
    public IDeleteBaseInfoService deleteBaseInfoService
    {
        get
        {
            return _deleteBaseInfoService = _deleteBaseInfoService ?? new DeleteBaseInfoService(_context, _appLogService);
        }
    }

    private IGetAllBaseInfoService _getAllBaseInfoService;
    public IGetAllBaseInfoService getAllBaseInfoService
    {
        get
        {
            return _getAllBaseInfoService = _getAllBaseInfoService ?? new GetAllBaseInfoService(_context, _httpContextAccessor);
        }
    }

    private IGetBaseInfoForDetailsService _getBaseInfoForDetailsService;
    public IGetBaseInfoForDetailsService getBaseInfoForDetailsService
    {
        get
        {
            return _getBaseInfoForDetailsService = _getBaseInfoForDetailsService ?? new GetBaseInfoForDetailsService(_context, _appLogService);
        }
    }

    private IGetBaseInfoWithIdService _getBaseInfoWithIdService;
    public IGetBaseInfoWithIdService getBaseInfoWithIdService
    {
        get
        {
            return _getBaseInfoWithIdService = _getBaseInfoWithIdService ?? new GetBaseInfoWithIdService(_context, _appLogService);
        }
    }

    private IGetAllBaseInfoForComboService _getAllBaseInfoForComboService;
    public IGetAllBaseInfoForComboService getAllBaseInfoForComboService
    {
        get
        {
            return _getAllBaseInfoForComboService = _getAllBaseInfoForComboService ?? new GetAllBaseInfoForComboService(_context, _appLogService);
        }
    }

    private IGetAllBaseInfoWithBaseInfoTypeNameService _getAllBaseInfoWithBaseInfoTypeNameService;
    public IGetAllBaseInfoWithBaseInfoTypeNameService getAllBaseInfoWithBaseInfoTypeNameService
    {
        get
        {
            return _getAllBaseInfoWithBaseInfoTypeNameService = _getAllBaseInfoWithBaseInfoTypeNameService ?? new GetAllBaseInfoWithBaseInfoTypeNameService(_context, _appLogService);
        }
    }

    private IGetAllUnitsInDictionaryService? _getAllUnitsInDictionaryService;

    public IGetAllUnitsInDictionaryService GetAllUnitsInDictionaryService
    {
        get
        {
            return _getAllUnitsInDictionaryService ??= new GetAllUnitsInDictionaryService(_context, _httpContextAccessor);
        }
    }

    private IGetAllClassesService? _getAllClassesService;
    public IGetAllClassesService GetAllClassesService => _getAllClassesService ??= new GetAllClassesService(_context);
}