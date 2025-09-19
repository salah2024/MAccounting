using Accounting.Application.Interface.Application.SellFactorSection.InvoiceDraft.Commands;
using Accounting.Application.Interface.Application.SellFactorSection.InvoiceDraft.Queries;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.IraqSection.SellFactorSection.InvoiceDraft.Queries;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.SellFactor;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Commands.DeleteSellFactor;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Commands.InsertNewSellFactorTemp;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Commands.UpdateSellFactor;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.CheckForNotConfirmedFactor;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAccountingHeadDefaultForSellFactor;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllAccountingHeadForSellFactor;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllAccountingHeadForSellFactorWithFilter;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllCurrencyForInsertNewSellFactor;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllCustomerForSellFactorInsert;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllCustomerPlaceInfoWithUserInfoId;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllOffTypeForSellFactorInsert;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllPayingTypeForSellFactorInsert;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllPayingTypeMixedForInsertSellFactor;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllSellFactor;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAlluserForRequesterAndReciverForInsertNewSellFactor;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllUserRequesterWithUserGroupForSellFactor;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllUsersWithUserGroupForSellFactor;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllVisitorForSellFactorInsert;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetBanksForSellFactorCheques;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetConfirmedFactorsForOutgoingRemittance;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetGenerateCodeForSellFactorInsert;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetSellFactorCarryPriceType;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetSellFactorType;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetSellFactorWithDetails;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetSellFactorWithId;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetVisitorDailySales;
using Accounting.Application.Interface.SellFactorSection.SellFactorConfirm.Commands;
using Accounting.Application.Interface.SellFactorSection.SellFactorConfirm.Commands.ConfirmSellFactor;
using Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Commands.ModifyProductStockToMax;
using Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Queries.GetUserInvoiceDraftCount;
using Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Queries.GetUserInvoiceDraftProducts;
using Accounting.Application.Services.IraqSection.SellFactorSection.InvoiceDraft.Queries.GetIraqUserInvoiceDraftProducts;
using Accounting.Application.Services.SellFactorSection.SellFactor.Commands.DeleteSellFactor;
using Accounting.Application.Services.SellFactorSection.SellFactor.Commands.InsertNewSellFactorTemp;
using Accounting.Application.Services.SellFactorSection.SellFactor.Commands.UpdateSellFactor;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.CheckForNotConfirmedFactor;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAccountingHeadDefaultForSellFactor;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllAccountingHeadForSellFactor;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllAccountingHeadForSellFactorWithFilter;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllCurrencyForInsertNewSellFactor;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllCustomerForSellFactorInsert;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllCustomerPlaceInfoWithUserInfoId;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllOffTypeForSellFactorInsert;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllPayingTypeForSellFactorInsert;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllPayingTypeMixedForInsertSellFactor;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllSellFactor;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAlluserForRequesterAndReciverForInsertNewSellFactor;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllUserRequesterWithUserGroupForSellFactor;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllUsersWithUserGroupForSellFactor;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllVisitorForSellFactorInsert;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetBanksForSellFactorCheques;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetConfirmedFactorsForOutgoingRemittance;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetGenerateCodeForSellFactorInsert;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetSellFactorCarryPriceType;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetSellFactorType;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetSellFactorWithId;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetVisitorDailySales;
using Accounting.Application.Services.SellFactorSection.SellFactorConfirm.Commands;
using Accounting.Application.Services.SellFactorSection.SellFactorConfirm.Commands.ConfirmSellFactor;
using Accounting.Application.Services.SellFactorSection.SellFactorConfirm.Commands.ConfirmSellFactorTemp;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptWithDetails;
using AutoMapper;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.SellFactor;

public class SellFactorFacad : ISellFactorFacad
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IDateTimeService _dateTimeService;
    private readonly IMapper _mapper;

    public SellFactorFacad(IDataBaseContext context, IAppLogService appLogService, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService, IMapper mapper)
    {
        _context = context;
        _appLogService = appLogService;
        _httpContextAccessor = httpContextAccessor;
        _dateTimeService = dateTimeService;
        _mapper = mapper;

    }
    private IGetGenerateCodeForSellFactorInsertService _getGenerateCodeForSellFactorInsertService;
    public IGetGenerateCodeForSellFactorInsertService getGenerateCodeForSellFactorInsertService
    {
        get
        {
            return _getGenerateCodeForSellFactorInsertService = _getGenerateCodeForSellFactorInsertService ?? new GetGenerateCodeForSellFactorInsertService(_context, _appLogService);
        }
    }

    private IGetAllCurrencyForInsertNewSellFactorService _GetAllCurrencyForInsertNewSellFactor;
    public IGetAllCurrencyForInsertNewSellFactorService GetAllCurrencyForInsertNewSellFactor
    {
        get
        {
            return _GetAllCurrencyForInsertNewSellFactor = _GetAllCurrencyForInsertNewSellFactor ??
                                                           new GetAllCurrencyForInsertNewSellFactorService(_context, _httpContextAccessor);
        }
    }

    private IGetAllPayingTypeMixedForInsertSellFactorService _GetAllPayingTypeMixedForInsertSellFactor;
    public IGetAllPayingTypeMixedForInsertSellFactorService GetAllPayingTypeMixedForInsertSellFactor
    {
        get
        {
            return _GetAllPayingTypeMixedForInsertSellFactor = _GetAllPayingTypeMixedForInsertSellFactor ??
                                                               new GetAllPayingTypeMixedForInsertSellFactorService(
                                                                   _context, _appLogService);
        }
    }

    private IGetAllVisitorForSellFactorInsertService _GetAllVisitorForSellFactorInsertService;
    public IGetAllVisitorForSellFactorInsertService GetAllVisitorForSellFactorInsertService
    {
        get
        {
            return _GetAllVisitorForSellFactorInsertService = _GetAllVisitorForSellFactorInsertService ??
                                                              new GetAllVisitorForSellFactorInsertService(_context,
                                                                  _appLogService);
        }
    }

    private IGetAlluserForRequesterAndReciverForInsertNewSellFactorService
        _GetGetAlluserForRequesterAndReciverForInsertNewSellFactor;
    public IGetAlluserForRequesterAndReciverForInsertNewSellFactorService GetGetAlluserForRequesterAndReciverForInsertNewSellFactor
    {
        get
        {
            return _GetGetAlluserForRequesterAndReciverForInsertNewSellFactor =
                _GetGetAlluserForRequesterAndReciverForInsertNewSellFactor ??
                new GetAlluserForRequesterAndReciverForInsertNewSellFactorService(_context, _appLogService);
        }
    }

    private IGetAllCustomerForSellFactorInsertService _GetGetAllCustomerForSellFactorInsertService;
    public IGetAllCustomerForSellFactorInsertService GetGetAllCustomerForSellFactorInsertService
    {
        get
        {
            return _GetGetAllCustomerForSellFactorInsertService = _GetGetAllCustomerForSellFactorInsertService ??
                                                                  new GetAllCustomerForSellFactorInsertService(_context);
        }
    }

    private IGetAllOffTypeForSellFactorInsertService _AllOffTypeForSellFactorInsertService;
    public IGetAllOffTypeForSellFactorInsertService AllOffTypeForSellFactorInsertService
    {
        get
        {
            return _AllOffTypeForSellFactorInsertService = _AllOffTypeForSellFactorInsertService ??
                                                           new GetAllOffTypeForSellFactorInsertService(_context,
                                                               _appLogService);
        }
    }

    private IGetAllPayingTypeForSellFactorInsertService _GetAllPayingTypeForSellFactorInsertService;
    public IGetAllPayingTypeForSellFactorInsertService GetAllPayingTypeForSellFactorInsertService
    {
        get
        {
            return _GetAllPayingTypeForSellFactorInsertService = _GetAllPayingTypeForSellFactorInsertService ??
                                                                 new GetAllPayingTypeForSellFactorInsertService(
                                                                     _context, _appLogService);
        }

    }

    //private IGetAllProductModelForSelFactorService _GetAllProductModelForSelFactorService;
    //public IGetAllProductModelForSelFactorService GetAllProductModelForSelFactorService
    //{
    //get
    //{
    //return _GetAllProductModelForSelFactorService = _GetAllProductModelForSelFactorService ??
    //            new GetAllProductModelForSelFactorService(_context);
    //}
    //}

    private IGetAllSellFactorService _getAllSellFactorService;
    public IGetAllSellFactorService getAllSellFactorService
    {
        get
        {
            return _getAllSellFactorService = _getAllSellFactorService ?? new GetAllSellFactorService(_context, _httpContextAccessor);
        }
    }

    //private IInsertNewSellFactorService _insertNewSellFactorService;
    //public IInsertNewSellFactorService insertNewSellFactorService
    //{
    //    get
    //    {
    //        return _insertNewSellFactorService = _insertNewSellFactorService ?? new InsertNewSellFactorService(_context);
    //    }
    //}

    private IGetAllUsersWithUserGroupForSellFactorService _getAllUsersWithUserGroupForSellFactorService;
    public IGetAllUsersWithUserGroupForSellFactorService getAllUsersWithUserGroupForSellFactorService
    {
        get
        {
            return _getAllUsersWithUserGroupForSellFactorService = _getAllUsersWithUserGroupForSellFactorService ?? new GetAllUsersWithUserGroupForSellFactorService(_context, _appLogService);
        }
    }

    private IGetSellFactorTypeService _getSellFactorTypeService;
    public IGetSellFactorTypeService getSellFactorTypeService
    {
        get
        {
            return _getSellFactorTypeService = _getSellFactorTypeService ?? new GetSellFactorTypeService(_context, _httpContextAccessor);
        }
    }

    private IGetAllUserRequesterWithUserGroupForSellFactorService _getAllUserRequesterWithUserGroupForSellFactorService;
    public IGetAllUserRequesterWithUserGroupForSellFactorService getAllUserRequesterWithUserGroupForSellFactorService
    {
        get
        {
            return _getAllUserRequesterWithUserGroupForSellFactorService = _getAllUserRequesterWithUserGroupForSellFactorService ?? new GetAllUserRequesterWithUserGroupForSellFactorService(_context, _appLogService);
        }
    }

    private IConfirmSellFactorService _confirmSellFactorService;
    public IConfirmSellFactorService confirmSellFactorService
    {
        get
        {
            return _confirmSellFactorService = _confirmSellFactorService ?? new ConfirmSellFactorService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IConfirmSellFactorTempService _confirmSellFactorTempService;
    public IConfirmSellFactorTempService confirmSellFactorTempService
    {
        get
        {
            return _confirmSellFactorTempService = _confirmSellFactorTempService ?? new ConfirmSellFactorTempService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IGetAllAccountingHeadForSellFactorService _getAllAccountingHeadForSellFactorService;
    public IGetAllAccountingHeadForSellFactorService getAllAccountingHeadForSellFactorService
    {
        get
        {
            return _getAllAccountingHeadForSellFactorService = _getAllAccountingHeadForSellFactorService ?? new GetAllAccountingHeadForSellFactorService(_context);
        }
    }

    private IGetAllAccountingHeadForSellFactorWithFilterService _getAllAccountingHeadForSellFactorWithFilterService;
    public IGetAllAccountingHeadForSellFactorWithFilterService getAllAccountingHeadForSellFactorWithFilterService
    {
        get
        {
            return _getAllAccountingHeadForSellFactorWithFilterService = _getAllAccountingHeadForSellFactorWithFilterService ?? new GetAllAccountingHeadForSellFactorWithFilterService(_context);
        }
    }

    private IGetAccountingHeadDefaultForSellFactorService _getAccountingHeadDefaultForSellFactorService;
    public IGetAccountingHeadDefaultForSellFactorService getAccountingHeadDefaultForSellFactorService
    {
        get
        {
            return _getAccountingHeadDefaultForSellFactorService =
                _getAccountingHeadDefaultForSellFactorService ?? new GetAccountingHeadDefaultForSellFactorService(_context);
        }
    }
    private IGetBanksForSellFactorChequesService _getBanksForSellFactorChequesService;
    public IGetBanksForSellFactorChequesService getBanksForSellFactorChequesService
    {
        get
        {
            return _getBanksForSellFactorChequesService = _getBanksForSellFactorChequesService ?? new GetBanksForSellFactorChequesService(_context, _httpContextAccessor);
        }
    }

    private IDeleteSellFactorService _deleteSellFactorService;
    public IDeleteSellFactorService deleteSellFactorService
    {
        get
        {
            return _deleteSellFactorService = _deleteSellFactorService ?? new DeleteSellFactorService(_context, _dateTimeService, _httpContextAccessor);
        }
    }

    private IUpdateSellFactorService _updateSellFactorService;
    public IUpdateSellFactorService updateSellFactorService
    {
        get
        {
            return _updateSellFactorService = _updateSellFactorService ?? new UpdateSellFactorService(_context, _httpContextAccessor, _dateTimeService, _mapper);
        }
    }

    private IGetSellFactorWithIdService _getSellFactorWithIdService;
    public IGetSellFactorWithIdService getSellFactorWithIdService
    {
        get
        {
            return _getSellFactorWithIdService = _getSellFactorWithIdService ?? new GetSellFactorWithIdService(_context);
        }
    }

    private IGetSellFactorWithDetailsService _getSellFactorWithDetailsService;
    public IGetSellFactorWithDetailsService getSellFactorWithDetailsService
    {
        get
        {
            return _getSellFactorWithDetailsService = _getSellFactorWithDetailsService ?? new GetSellFactorWithDetailsService(_context);
        }
    }
    private IInsertNewSellFactorTempService _insertNewSellFactorTempService;
    public IInsertNewSellFactorTempService insertNewSellFactorTempService
    {
        get
        {
            return _insertNewSellFactorTempService = _insertNewSellFactorTempService ?? new InsertNewSellFactorTempService(_context, _httpContextAccessor, _dateTimeService);
        }
    }
    private IGetSellFactorCarryPriceTypeService _getSellFactorCarryPriceTypeService;
    public IGetSellFactorCarryPriceTypeService getSellFactorCarryPriceTypeService
    {
        get
        {
            return _getSellFactorCarryPriceTypeService = _getSellFactorCarryPriceTypeService ?? new GetSellFactorCarryPriceTypeService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IGetVisitorDailySalesService? _getVisitorDailySalesService;
    public IGetVisitorDailySalesService GetVisitorDailySalesService => _getVisitorDailySalesService ??= new GetVisitorDailySalesService(_context, _mapper, _httpContextAccessor);

    private IGetConfirmedFactorsForOutgoingRemittanceService? _getFactorsForExitRemittanceService;
    public IGetConfirmedFactorsForOutgoingRemittanceService GetConfirmedFactorsForOutgoingRemittanceService => _getFactorsForExitRemittanceService ??= new GetConfirmedFactorsForOutgoingRemittanceService(_context, _mapper, _httpContextAccessor);

    private ICheckForNotConfirmedFactorService? _checkForNotConfirmedFactorService;
    public ICheckForNotConfirmedFactorService CheckForNotConfirmedFactorService => _checkForNotConfirmedFactorService ??= new CheckForNotConfirmedFactorService(_context);

    private IModifyProductStockToMaxService? _modifyProductStockToMaxService;
    public IModifyProductStockToMaxService ModifyProductStockToMaxService => _modifyProductStockToMaxService ??= new ModifyProductStockToMaxService(_context, _httpContextAccessor);

    private IGetUserInvoiceDraftCountService? _getUserInvoiceDraftCountService;
    public IGetUserInvoiceDraftCountService GetUserInvoiceDraftCountService => _getUserInvoiceDraftCountService ??= new GetUserInvoiceDraftCountService(_context, _httpContextAccessor);

    private IGetAllCustomerPlaceInfoWithUserInfoIdService _getAllCustomerPlaceInfoWithUserInfoIdService;
    public IGetAllCustomerPlaceInfoWithUserInfoIdService getAllCustomerPlaceInfoWithUserInfoIdService
    {
        get
        {
            return _getAllCustomerPlaceInfoWithUserInfoIdService = _getAllCustomerPlaceInfoWithUserInfoIdService ?? new GetAllCustomerPlaceInfoWithUserInfoIdService(_context);
        }
    }

    private IGetUserInvoiceDraftProductsService? _getUserInvoiceDraftProductsService;
    public IGetUserInvoiceDraftProductsService GetUserInvoiceDraftProductsService => _getUserInvoiceDraftProductsService ??= new GetUserInvoiceDraftProductsService(_context, _httpContextAccessor);

    private IGetIraqUserInvoiceDraftProductsService? _getIraqUserInvoiceDraftProductsService;
    public IGetIraqUserInvoiceDraftProductsService GetIraqUserInvoiceDraftProductsService => _getIraqUserInvoiceDraftProductsService ??= new GetIraqUserInvoiceDraftProductsService(_context, _httpContextAccessor);
}