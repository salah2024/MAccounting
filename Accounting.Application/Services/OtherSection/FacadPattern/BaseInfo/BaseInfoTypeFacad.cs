using Accounting.Application.Interface.BaseInfoSection.BaseInfoType.Commands.DeleteBaseInfoType;
using Accounting.Application.Interface.BaseInfoSection.BaseInfoType.Commands.InsertDataToBaseInfo;
using Accounting.Application.Interface.BaseInfoSection.BaseInfoType.Commands.InsertNewBaseInfoType;
using Accounting.Application.Interface.BaseInfoSection.BaseInfoType.Commands.UpdateBaseInfoType;
using Accounting.Application.Interface.BaseInfoSection.BaseInfoType.Queries.GetAllBaseInfoType;
using Accounting.Application.Interface.BaseInfoSection.BaseInfoType.Queries.GetAllBaseInfoTypeForCombo;
using Accounting.Application.Interface.BaseInfoSection.BaseInfoType.Queries.GetBaseInfoTypeForDetails;
using Accounting.Application.Interface.BaseInfoSection.BaseInfoType.Queries.GetBaseInfoTypeWithId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Services.BaseInfoSection.BaseInfoType.Commands.DeleteBaseInfoType;
using Accounting.Application.Services.BaseInfoSection.BaseInfoType.Commands.InsertDataToBaseInfo;
using Accounting.Application.Services.BaseInfoSection.BaseInfoType.Commands.InsertNewBaseInfoType;
using Accounting.Application.Services.BaseInfoSection.BaseInfoType.Commands.UpdateBaseInfoType;
using Accounting.Application.Services.BaseInfoSection.BaseInfoType.Queries.GetAllBaseInfoType;
using Accounting.Application.Services.BaseInfoSection.BaseInfoType.Queries.GetAllBaseInfoTypeForCombo;
using Accounting.Application.Services.BaseInfoSection.BaseInfoType.Queries.GetBaseInfoTypeForDetails;
using Accounting.Application.Services.BaseInfoSection.BaseInfoType.Queries.GetBaseInfoTypeWithId;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.BaseInfo;

public class BaseInfoTypeFacad : IBaseInfoTypeFacad
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    public BaseInfoTypeFacad(IDataBaseContext context, IAppLogService appLogService, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _appLogService = appLogService;
        _httpContextAccessor = httpContextAccessor;
    }

    private IInsertNewBaseInfoTypeService _insertNewBaseInfoTypeService;
    public IInsertNewBaseInfoTypeService insertNewBaseInfoTypeService
    {
        get
        {
            return _insertNewBaseInfoTypeService = _insertNewBaseInfoTypeService ?? new InsertNewBaseInfoTypeService(_context, _appLogService);
        }
    }

    private IUpdateBaseInfoTypeService _updateBaseInfoTypeService;
    public IUpdateBaseInfoTypeService updateBaseInfoTypeService
    {
        get
        {
            return _updateBaseInfoTypeService = _updateBaseInfoTypeService ?? new UpdateBaseInfoTypeService(_context, _appLogService);
        }
    }

    private IDeleteBaseInfoTypeService _deleteBaseInfoTypeService;
    public IDeleteBaseInfoTypeService deleteBaseInfoTypeService
    {
        get
        {
            return _deleteBaseInfoTypeService = _deleteBaseInfoTypeService ?? new DeleteBaseInfoTypeService(_context, _appLogService);
        }
    }

    private IGetAllBaseInfoTypeService _getAllBaseInfoTypeService;
    public IGetAllBaseInfoTypeService getAllBaseInfoTypeService
    {
        get
        {
            return _getAllBaseInfoTypeService = _getAllBaseInfoTypeService ?? new GetAllBaseInfoTypeService(_context, _appLogService);
        }
    }

    private IGetBaseInfoTypeForDetailsService _getBaseInfoTypeForDetailsService;
    public IGetBaseInfoTypeForDetailsService getBaseInfoTypeForDetailsService
    {
        get
        {
            return _getBaseInfoTypeForDetailsService = _getBaseInfoTypeForDetailsService ?? new GetBaseInfoTypeForDetailsService(_context, _appLogService);
        }
    }

    private IGetBaseInfoTypeWithIdService _getBaseInfoTypeWithIdService;
    public IGetBaseInfoTypeWithIdService getBaseInfoTypeWithIdService
    {
        get
        {
            return _getBaseInfoTypeWithIdService = _getBaseInfoTypeWithIdService ?? new GetBaseInfoTypeWithIdService(_context, _httpContextAccessor);
        }
    }

    private IGetAllBaseInfoTypeForComboService _getAllBaseInfoTypeForComboService;
    public IGetAllBaseInfoTypeForComboService getAllBaseInfoTypeForComboService
    {
        get
        {
            return _getAllBaseInfoTypeForComboService = _getAllBaseInfoTypeForComboService ?? new GetAllBaseInfoTypeForComboService(_context, _httpContextAccessor);
        }
    }

    private IInsertDataToBaseInfoTypeService _insertDataToBaseInfoTypeService;
    public IInsertDataToBaseInfoTypeService insertDataToBaseInfoTypeService
    {
        get
        {
            return _insertDataToBaseInfoTypeService = _insertDataToBaseInfoTypeService ?? new InsertDataToBaseInfoTypeService(_context);
        }
    }
}