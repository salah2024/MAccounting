using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAllCostCenterGroupSelectedForAccountingHead;
using Accounting.Application.Interface.DocumentSection.AccountingHeadCostCenter.Queries.GetAllCostCenterWithAccountingHeadIdForDocumentDetails;
using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllCostCenterGroupSelectedForAccountingHead;
using Accounting.Application.Services.DocumentSection.AccountingHeadCostCenter.Queries.AccountingHeadCostCenter;
using DbLogger.Core.Application;
using Accounting.Application.Interface.OtherSection.FacadPattern.AccountingHead;

namespace Accounting.Application.Services.OtherSection.FacadPattern.AccountingHead;

public class AccountingHeadCostCenterFacad : IAccountingHeadCostCenterFacad
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public AccountingHeadCostCenterFacad(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }


    private IGetAllCostCenterWithAccountingHeadIdForDocumentDetailsService _getAllCostCenterWithAccountingHeadIdForDocumentDetailsService;
    public IGetAllCostCenterWithAccountingHeadIdForDocumentDetailsService getAllCostCenterWithAccountingHeadIdForDocumentDetailsService
    {
        get
        {
            return _getAllCostCenterWithAccountingHeadIdForDocumentDetailsService = _getAllCostCenterWithAccountingHeadIdForDocumentDetailsService
                ?? new GetAllCostCenterWithAccountingHeadIdForDocumentDetailsService(_context);
        }
    }

    private IGetAllCostCenterGroupSelectedForAccountingHeadService _getAllCostCenterGroupSelectedForAccountingHeadService;
    public IGetAllCostCenterGroupSelectedForAccountingHeadService getAllCostCenterGroupSelectedForAccountingHeadService
    {
        get
        {
            return _getAllCostCenterGroupSelectedForAccountingHeadService = _getAllCostCenterGroupSelectedForAccountingHeadService
                                                                            ?? new GetAllCostCenterGroupSelectedForAccountingHeadService(_context, _appLogService);
        }
    }
}