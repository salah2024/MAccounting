using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountingHead.Commands.DeleteAccountingHead;
using Accounting.Application.Interface.DocumentSection.AccountingHead.Commands.InsertNewAccountingHead;
using Accounting.Application.Interface.DocumentSection.AccountingHead.Commands.UpdateAccountingHead;
using Accounting.Application.Interface.DocumentSection.AccountingHead.Commands.UpdateAccountingHeadParent;
using Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAccountingHeadForDetails;
using Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAccountingHeadWithId;
using Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAllAccountingHead;
using Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetGenerateCodeForAccountingHeadInsert;
using Accounting.Application.Interface.DocumentSection.AccountingHeadCostCenter.Commands.DeleteAccountingHeadCostCenter;
using Accounting.Application.Interface.DocumentSection.AccountingHeadCostCenter.Commands.InsertNewAccountingHeadCostCenter;
using Accounting.Application.Interface.DocumentSection.AccountingHeadCostCenter.Commands.UpdateAccountingHeadCostCenter;
using Accounting.Application.Interface.DocumentSection.AccountingHeadCostCenter.Queries.GetAccountingHeadCostCenterForDetails;
using Accounting.Application.Interface.DocumentSection.AccountingHeadCostCenter.Queries.GetAccountingHeadCostCenterForUpdate;
using Accounting.Application.Interface.DocumentSection.AccountingHeadCostCenter.Queries.GetAccountingHeadCostCenterWithId;
using Accounting.Application.Interface.DocumentSection.AccountingHeadCostCenter.Queries.GetAllAccountingHeadCostCenter;
using Accounting.Application.Services.DocumentSection.AccountingHead.Commands.DeleteAccountingHead;
using Accounting.Application.Services.DocumentSection.AccountingHead.Commands.InsertNewAccountingHead;
using Accounting.Application.Services.DocumentSection.AccountingHead.Commands.UpdateAccountingHead;
using Accounting.Application.Services.DocumentSection.AccountingHead.Commands.UpdateAccountingHeadParent;
using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAccountingHeadForDetails;
using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAccountingHeadWithId;
using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllAccountingHead;
using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetGenerateCodeForAccountingHeadInsert;
using Accounting.Application.Services.DocumentSection.AccountingHeadCostCenter.Commands.DeleteAccountingHeadCostCenter;
using Accounting.Application.Services.DocumentSection.AccountingHeadCostCenter.Commands.InsertNewAccountingHeadCostCenter;
using Accounting.Application.Services.DocumentSection.AccountingHeadCostCenter.Commands.UpdateAccountingHeadCostCenter;
using Accounting.Application.Services.DocumentSection.AccountingHeadCostCenter.Queries.GetAccountingHeadCostCenterForDetails;
using Accounting.Application.Services.DocumentSection.AccountingHeadCostCenter.Queries.GetAccountingHeadCostCenterForUpdate;
using Accounting.Application.Services.DocumentSection.AccountingHeadCostCenter.Queries.GetAccountingHeadCostCenterWithId;
using Accounting.Application.Services.DocumentSection.AccountingHeadCostCenter.Queries.GetAllAccountingHeadCostCenter;
using DbLogger.Core.Application;
using Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAllCostCenterForAccountingHead;
using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllCostCenterForAccountingHead;
using Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAllCostCenterGroupForAccountingHead;
using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllCostCenterGroupForAccountingHead;
using Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAllUserGroupSelectedForAccountingHead;
using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllUserGroupSelectedForAccountingHead;
using Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAllCostCenterSelectedForAccountingHead;
using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllCostCenterSelectedForAccountingHead;
using Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAllCostCenterGroupSelectedForAccountingHead;
using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllCostCenterGroupSelectedForAccountingHead;
using Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAllNatureForAccountingHead;
using Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAllSumDocumentDetailsForAHSelected;
using Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAllSumDocumentDetailsWithDateForAHSelected;
using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllNatureForAccountingHead;
using Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAllUserGroupForAccountingHead;
using Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetInfoFromParentForDefaultDataForAccountingHeadInsert;
using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllUserGroupForAccountingHead;
using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetInfoFromParentForDefaultDataForAccountingHeadInsert;
using Accounting.Application.Interface.OtherSection.FacadPattern.AccountingHead;
using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllSumDocumentDetailsForAHSelected;
using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllSumDocumentDetailsWithDateForAHSelected;
using Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAccountingHeadRequiredDetailedFields;
using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAccountingHeadRequiredDetailedFields;
using Accounting.Application.Interface.DateTimeSection;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.AccountingHead;

public class AccountingHeadFacad : IAccountingHeadFacad
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    private readonly IDateTimeService _dateTimeService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AccountingHeadFacad(IDataBaseContext context, IAppLogService appLogService,IDateTimeService dateTimeService, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _appLogService = appLogService;
        _dateTimeService = dateTimeService;
        _httpContextAccessor = httpContextAccessor;
    }
    private IInsertNewAccountingHeadService _insertNewAccountingHeadService;
    public IInsertNewAccountingHeadService insertNewAccountingHeadService
    {
        get
        {
            return _insertNewAccountingHeadService = _insertNewAccountingHeadService ?? new InsertNewAccountingHeadService(_context,_dateTimeService);
        }
    }

    private IUpdateAccountingHeadService _updateAccountingHeadService;
    public IUpdateAccountingHeadService updateAccountingHeadService
    {
        get
        {
            return _updateAccountingHeadService = _updateAccountingHeadService ?? new UpdateAccountingHeadService(_context, _appLogService);
        }
    }

    private IDeleteAccountingHeadService _deleteAccountingHeadService;
    public IDeleteAccountingHeadService deleteAccountingHeadService
    {
        get
        {
            return _deleteAccountingHeadService = _deleteAccountingHeadService ?? new DeleteAccountingHeadService(_context, _appLogService);
        }
    }

    private IUpdateAccountingHeadParentService _updateAccountingHeadParentService;
    public IUpdateAccountingHeadParentService updateAccountingHeadParentService
    {
        get
        {
            return _updateAccountingHeadParentService = _updateAccountingHeadParentService ?? new UpdateAccountingHeadParentService(_context, _appLogService);
        }
    }

    private IGetAccountingHeadForDetailsService _getAccountingHeadForDetailsService;
    public IGetAccountingHeadForDetailsService getAccountingHeadForDetailsService
    {
        get
        {
            return _getAccountingHeadForDetailsService = _getAccountingHeadForDetailsService ?? new GetAccountingHeadForDetailsService(_context, _appLogService);
        }
    }

    private IGetAccountingHeadWithIdService _getAccountingHeadWithIdService;
    public IGetAccountingHeadWithIdService getAccountingHeadWithIdService
    {
        get
        {
            return _getAccountingHeadWithIdService = _getAccountingHeadWithIdService ?? new GetAccountingHeadWithIdService(_context, _appLogService);
        }
    }

    private IGetAllAccountingHeadService _getAllAccountingHeadService;
    public IGetAllAccountingHeadService getAllAccountingHeadService
    {
        get
        {
            return _getAllAccountingHeadService = _getAllAccountingHeadService ?? new GetAllAccountingHeadService(_context, _appLogService);
        }
    }

    private IGetGenerateCodeForAccountingHeadInsertService _getGenerateCodeForInsertService;
    public IGetGenerateCodeForAccountingHeadInsertService getGenerateCodeForInsertService
    {
        get
        {
            return _getGenerateCodeForInsertService = _getGenerateCodeForInsertService ?? new GetGenerateCodeForAccountingHeadInsertService(_context, _appLogService);
        }
    }

    private IInsertNewAccountingHeadCostCenterService _insertNewAccountingHeadCostCenterService;
    public IInsertNewAccountingHeadCostCenterService insertNewAccountingHeadCostCenterService
    {
        get
        {
            return _insertNewAccountingHeadCostCenterService = _insertNewAccountingHeadCostCenterService ?? new InsertNewAccountingHeadCostCenterService(_context, _appLogService);
        }
    }

    private IGetAllAccountingHeadCostCenterService _getAllAccountingHeadCostCenterService;
    public IGetAllAccountingHeadCostCenterService getAllAccountingHeadCostCenterService
    {
        get
        {
            return _getAllAccountingHeadCostCenterService = _getAllAccountingHeadCostCenterService ?? new GetAllAccountingHeadCostCenterService(_context);
        }
    }

    private IGetAccountingHeadCostCenterWithIdService _getAccountingHeadCostCenterWithIdService;
    public IGetAccountingHeadCostCenterWithIdService getAccountingHeadCostCenterWithIdService
    {
        get
        {
            return _getAccountingHeadCostCenterWithIdService = _getAccountingHeadCostCenterWithIdService ?? new GetAccountingHeadCostCenterWithIdService(_context);
        }
    }

    private IGetAccountingHeadCostCenterForUpdateService _getAccountingHeadCostCenterForUpdateService;
    public IGetAccountingHeadCostCenterForUpdateService getAccountingHeadCostCenterForUpdateService
    {
        get
        {
            return _getAccountingHeadCostCenterForUpdateService = _getAccountingHeadCostCenterForUpdateService ?? new GetAccountingHeadCostCenterForUpdateService(_context);
        }
    }

    private IGetAccountingHeadCostCenterForDetailsService _getAccountingHeadCostCenterForDetailsService;
    public IGetAccountingHeadCostCenterForDetailsService getAccountingHeadCostCenterForDetailsService
    {
        get
        {
            return _getAccountingHeadCostCenterForDetailsService = _getAccountingHeadCostCenterForDetailsService ?? new GetAccountingHeadCostCenterForDetailsService(_context);
        }
    }

    private IDeleteAccountingHeadCostCenterService _deleteAccountingHeadCostCenterService;
    public IDeleteAccountingHeadCostCenterService deleteAccountingHeadCostCenterService
    {
        get
        {
            return _deleteAccountingHeadCostCenterService = _deleteAccountingHeadCostCenterService ?? new DeleteAccountingHeadCostCenterService(_context);
        }
    }

    private IUpdateAccountingHeadCostCenterService _updateAccountingHeadCostCenterService;
    public IUpdateAccountingHeadCostCenterService updateAccountingHeadCostCenterService
    {
        get
        {
            return _updateAccountingHeadCostCenterService = _updateAccountingHeadCostCenterService ?? new UpdateAccountingHeadCostCenterService(_context);
        }
    }

    private IGetAllCostCenterForAccountingHeadService _getAllCostCenterForAccountingHeadService;
    public IGetAllCostCenterForAccountingHeadService getAllCostCenterForAccountingHeadService
    {
        get
        {
            return _getAllCostCenterForAccountingHeadService = _getAllCostCenterForAccountingHeadService ?? new GetAllCostCenterForAccountingHeadService(_context, _appLogService);
        }
    }

    private IGetAllCostCenterGroupForAccountingHeadService _getAllCostCenterGroupForAccountingHeadService;
    public IGetAllCostCenterGroupForAccountingHeadService getAllCostCenterGroupForAccountingHeadService
    {
        get
        {
            return _getAllCostCenterGroupForAccountingHeadService = _getAllCostCenterGroupForAccountingHeadService ?? new GetAllCostCenterGroupForAccountingHeadService(_context, _appLogService);
        }
    }

    private IGetAllUserGroupSelectedForAccountingHeadService _getAllUserGroupSelectedForAccountingHeadService;
    public IGetAllUserGroupSelectedForAccountingHeadService getAllUserGroupSelectedForAccountingHeadService
    {
        get
        {
            return _getAllUserGroupSelectedForAccountingHeadService = _getAllUserGroupSelectedForAccountingHeadService ?? new GetAllUserGroupSelectedForAccountingHeadService(_context, _appLogService);
        }
    }

    private IGetAllCostCenterSelectedForAccountingHeadService _getAllCostCenterSelectedForAccountingHeadService;
    public IGetAllCostCenterSelectedForAccountingHeadService getAllCostCenterSelectedForAccountingHeadService
    {
        get
        {
            return _getAllCostCenterSelectedForAccountingHeadService = _getAllCostCenterSelectedForAccountingHeadService
                                                                       ?? new GetAllCostCenterSelectedForAccountingHeadService(_context, _appLogService);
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
    private IGetAllNatureForAccountingHeadService _getAllNatureForAccountingHeadService;
    public IGetAllNatureForAccountingHeadService getAllNatureForAccountingHeadService
    {
        get
        {
            return _getAllNatureForAccountingHeadService = _getAllNatureForAccountingHeadService
                                                           ?? new GetAllNatureForAccountingHeadService(_context, _appLogService);
        }
    }

    private IGetAllUserGroupForAccountingHeadService _getAllUserGroupForAccountingHeadService;
    public IGetAllUserGroupForAccountingHeadService getAllUserGroupForAccountingHeadService
    {
        get
        {
            return _getAllUserGroupForAccountingHeadService = _getAllUserGroupForAccountingHeadService
                                                              ?? new GetAllUserGroupForAccountingHeadService(_context, _appLogService);
        }
    }

    private IGetInfoFromParentForDefaultDataForAccountingHeadInsertService
        _GetInfoFromParentForDefaultDataForAccountingHeadInsertService;
    public IGetInfoFromParentForDefaultDataForAccountingHeadInsertService GetInfoFromParentForDefaultDataForAccountingHeadInsertService
    {
        get
        {
            return _GetInfoFromParentForDefaultDataForAccountingHeadInsertService =
                _GetInfoFromParentForDefaultDataForAccountingHeadInsertService ??
                new GetInfoFromParentForDefaultDataForAccountingHeadInsertService(_context, _appLogService);
        }
    }

    private IGetAllSumDocumentDetailsForAHSelectedService _GetAllSumDocumentDetailsForAHSelectedService;
    public IGetAllSumDocumentDetailsForAHSelectedService GetAllSumDocumentDetailsForAHSelectedService
    {
        get
        {
            return _GetAllSumDocumentDetailsForAHSelectedService = _GetAllSumDocumentDetailsForAHSelectedService ?? new GetAllSumDocumentDetailsForAHSelectedService(_context);
        }
    }

    private IGetAllSumDocumentDetailsWithDateForAHSelectedService
        _GetSumDocumentDetailsWithDateForAHSelectedService;
    public IGetAllSumDocumentDetailsWithDateForAHSelectedService GetSumDocumentDetailsWithDateForAHSelectedService
    {
        get
        {
            return _GetSumDocumentDetailsWithDateForAHSelectedService =
                _GetSumDocumentDetailsWithDateForAHSelectedService ??
                new GetAllSumDocumentDetailsWithDateForAHSelectedService(_context);
        }
    }


    private IGetAccountingHeadRequiredDetailedFieldsFromBIService _GetAccountingHeadRequiredDetailedFieldsFromBIService;
    public IGetAccountingHeadRequiredDetailedFieldsFromBIService GetAccountingHeadRequiredDetailedFieldsFromBIService
    {
        get
        {
            return _GetAccountingHeadRequiredDetailedFieldsFromBIService = _GetAccountingHeadRequiredDetailedFieldsFromBIService ??
                                                             new GetAccountingHeadRequiredDetailedFieldsFromBIService(_context,_httpContextAccessor);
        }
    }
}