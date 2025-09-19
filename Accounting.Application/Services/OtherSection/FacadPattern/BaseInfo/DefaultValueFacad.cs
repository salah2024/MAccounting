using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.BaseInfoSection.DefaultValue.Commands.DeleteDefaultValue;
using Accounting.Application.Interface.BaseInfoSection.DefaultValue.Commands.InsertNewDefaultValue;
using Accounting.Application.Interface.BaseInfoSection.DefaultValue.Commands.UpdateDefaultValue;
using Accounting.Application.Interface.BaseInfoSection.DefaultValue.Queries.GetAllDefaultValues;
using Accounting.Application.Interface.BaseInfoSection.DefaultValue.Queries.GetDefaultValueForDetails;
using Accounting.Application.Interface.BaseInfoSection.DefaultValue.Queries.GetDefaultValueWithId;
using Accounting.Application.Services.BaseInfoSection.DefaultValue.Commands.DeleteDefaultValue;
using Accounting.Application.Services.BaseInfoSection.DefaultValue.Commands.InsertNewDefaultValue;
using Accounting.Application.Services.BaseInfoSection.DefaultValue.Commands.UpdateDefaultValue;
using Accounting.Application.Services.BaseInfoSection.DefaultValue.Queries.GetAllDefaultValues;
using Accounting.Application.Services.BaseInfoSection.DefaultValue.Queries.GetDefaultValueForDetails;
using Accounting.Application.Services.BaseInfoSection.DefaultValue.Queries.GetDefaultValueWithId;
using DbLogger.Core.Application;
using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;

namespace Accounting.Application.Services.OtherSection.FacadPattern.BaseInfo;

public class DefaultValueFacad : IDefaultValueFacad
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public DefaultValueFacad(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    private IInsertNewDefaultValueService _insertNewDefaultValueService;
    public IInsertNewDefaultValueService insertNewDefaultValueService
    {
        get
        {
            return _insertNewDefaultValueService = _insertNewDefaultValueService ?? new InsertNewDefaultValueService(_context, _appLogService);
        }
    }

    private IUpdateDefaultValueService _updateDefaultValueService;
    public IUpdateDefaultValueService updateDefaultValueService
    {
        get
        {
            return _updateDefaultValueService = _updateDefaultValueService ?? new UpdateDefaultValueService(_context, _appLogService);
        }
    }

    private IDeleteDefaultValueService _deleteDefaultValueService;
    public IDeleteDefaultValueService deleteDefaultValueService
    {
        get
        {
            return _deleteDefaultValueService = _deleteDefaultValueService ?? new DeleteDefaultValueService(_context, _appLogService);
        }
    }

    private IGetAllDefaultValuesService _getAllDefaultValuesService;
    public IGetAllDefaultValuesService getAllDefaultValuesService
    {
        get
        {
            return _getAllDefaultValuesService = _getAllDefaultValuesService ?? new GetAllDefaultValuesService(_context, _appLogService);
        }
    }

    private IGetDefaultValueForDetailsService _getDefaultValueForDetailsService;
    public IGetDefaultValueForDetailsService getDefaultValueForDetailsService
    {
        get
        {
            return _getDefaultValueForDetailsService = _getDefaultValueForDetailsService ?? new GetDefaultValueForDetailsService(_context, _appLogService);
        }
    }

    private IGetDefaultValueWithIdService _getDefaultValueWithIdService;
    public IGetDefaultValueWithIdService getDefaultValueWithIdService
    {
        get
        {
            return _getDefaultValueWithIdService = _getDefaultValueWithIdService ?? new GetDefaultValueWithIdService(_context, _appLogService);
        }
    }
}