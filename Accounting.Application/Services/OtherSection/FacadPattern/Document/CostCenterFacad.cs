using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.CostCenter.Commands.DeleteCostCenter;
using Accounting.Application.Interface.DocumentSection.CostCenter.Commands.UpdateCostCenter;
using Accounting.Application.Interface.DocumentSection.CostCenter.Commands.InsertNewCostCenter;
using Accounting.Application.Services.DocumentSection.CostCenter.Commands.DeleteCostCenter;
using Accounting.Application.Services.DocumentSection.CostCenter.Commands.InsertNewCostCenter;
using Accounting.Application.Services.DocumentSection.CostCenter.Commands.UpdateCostCenter;
using Accounting.Application.Interface.DocumentSection.CostCenter.Queries.GetAllCostCenter;
using Accounting.Application.Services.DocumentSection.CostCenter.Queries.GetAllCostCenter;
using Accounting.Application.Interface.DocumentSection.CostCenter.Commands.UpdateCostCenterParent;
using Accounting.Application.Services.DocumentSection.CostCenter.Commands.UpdateCostCenterParent;
using Accounting.Application.Interface.DocumentSection.CostCenter.Queries.GetCostCenterForDetails;
using Accounting.Application.Interface.DocumentSection.CostCenter.Queries.GetCostCenterWithId;
using Accounting.Application.Services.DocumentSection.CostCenter.Queries.GetCostCenterForDetails;
using Accounting.Application.Services.DocumentSection.CostCenter.Queries.GetCostCenterWithId;
using DbLogger.Core.Application;
using Accounting.Application.Interface.DocumentSection.CostCenter.Queries.GetGenerateCodeForCostCenterInsert;
using Accounting.Application.Interface.DocumentSection.CostCenter.Queries.GetAllCostCenterWithCostCenterIdParent;
using Accounting.Application.Interface.DocumentSection.CostCenter.Commands.ChangeParentOfCostCenter;
using Accounting.Application.Services.DocumentSection.CostCenter.Commands.ChangeParentOfCostCenter;
using Accounting.Application.Services.DocumentSection.CostCenter.Queries.GetAllCostCenterWithCostCenterIdForDocumentDetails;
using Accounting.Application.Services.DocumentSection.CostCenter.Queries.GetGenericCodeForCostCenterInsert;
using Accounting.Application.Interface.OtherSection.FacadPattern.Document;
using Accounting.Application.Interface.DateTimeSection;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Document;

public class CostCenterFacad : ICostCenterFacad
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    private readonly IDateTimeService _dateTimeService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CostCenterFacad(IDataBaseContext context, IDateTimeService dateTimeService, IAppLogService appLogService, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _appLogService = appLogService;
        _httpContextAccessor = httpContextAccessor;
        _dateTimeService = dateTimeService;
    }

    private IInsertNewCostCenterService _InsertNewCostCenterService;

    public IInsertNewCostCenterService InsertNewCostCenterService
    {
        get
        {
            return _InsertNewCostCenterService = _InsertNewCostCenterService = _InsertNewCostCenterService ?? new InsertNewCostCenterService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IUpdateCostCenterService _UpdateCostCenterService;

    public IUpdateCostCenterService UpdateCostCenterService
    {
        get
        {
            return _UpdateCostCenterService = _UpdateCostCenterService ?? new UpdateCostCenterService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IDeleteCostCenterService _DeleteCostCenterService;

    public IDeleteCostCenterService DeleteCostCenterService
    {
        get
        {
            return _DeleteCostCenterService = _DeleteCostCenterService ?? new DeleteCostCenterService(_context, _appLogService);
        }
    }

    private IGetAllCostCenterService _GetAllCostCenterService;

    public IGetAllCostCenterService GetAllCostCenterService
    {
        get
        {
            return _GetAllCostCenterService = _GetAllCostCenterService ?? new GetAllCostCenterService(_context, _appLogService);
        }
    }

    private IUpdateCostCenterParentService _updateCostCenterParentService;

    public IUpdateCostCenterParentService updateCostCenterParentService
    {
        get
        {
            return _updateCostCenterParentService = _updateCostCenterParentService ?? new UpdateCostCenterParentService(_context, _appLogService);
        }
    }

    private IGetCostCenterForDetailsService _GetCostCenterForDetailsService;

    public IGetCostCenterForDetailsService GetCostCenterForDetailsService
    {
        get
        {
            return _GetCostCenterForDetailsService = _GetCostCenterForDetailsService ?? new GetCostCenterForDetailsService(_context, _appLogService);
        }
    }

    private IGetCostCenterWithIdService _GetCostCenterWithIdService;

    public IGetCostCenterWithIdService GetCostCenterWithIdService
    {
        get
        {
            return _GetCostCenterWithIdService = _GetCostCenterWithIdService ?? new GetCostCenterWithIdService(_context, _appLogService);
        }
    }

    private IGetGenerateCodeForCostCenterInsertService _GetGenericCodeForInsertService;

    public IGetGenerateCodeForCostCenterInsertService GetGenericCodeForInsertService
    {
        get
        {
            return _GetGenericCodeForInsertService = _GetGenericCodeForInsertService ?? new GetGenerateCodeForCostCenterInsertService(_context, _appLogService);
        }
    }

    private IChangeParentOfCostCenterService _ChangeParentOfCostCenterService;
    public IChangeParentOfCostCenterService ChangeParentOfCostCenterService
    {
        get
        {
            return _ChangeParentOfCostCenterService = _ChangeParentOfCostCenterService ?? new ChangeParentOfCostCenterService(_context, _appLogService);
        }
    }

    private IGetAllCostCenterWithCostCenterIdParentService _getAllCostCenterWithCostCenterIdParentService;

    public IGetAllCostCenterWithCostCenterIdParentService getAllCostCenterWithCostCenterIdParentService
    {
        get
        {
            return _getAllCostCenterWithCostCenterIdParentService =
                _getAllCostCenterWithCostCenterIdParentService ?? new GetAllCostCenterWithCostCenterIdParentService(_context, _appLogService);
        }
    }
}