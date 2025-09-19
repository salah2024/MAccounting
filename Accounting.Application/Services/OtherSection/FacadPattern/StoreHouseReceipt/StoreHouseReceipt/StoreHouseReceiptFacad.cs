using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.StoreHouseReceipt.StoreHouseReceipt;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetStorehouseReceiptPayingType;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Commands.DeleteStoreHouseReceipt;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Commands.DeleteStoreHouseReceiptPayingTypeMixedDocsMedia;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Commands.DeleteStoreHouseRecieptDocsMedia;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Commands.InsertStoreHouseReceiptPayingTypeMixedDocsMedia;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Commands.InsertStoreHouseRecieptDocsMedia;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Commands.UpdateStoreHouseReceipt;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAccountingHeadDefaultForStoreHouseReceipt;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetActiveChequePaperWithChequeBookIdForPayingTypeMixed;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllAccountingHeadForStoreHouseReceipt;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllChequeBookForPayingTypeMixed;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllStoreHouseReceipt;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllStoreHouseRecieptDocsMedia;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseRecieptDocsMediaWithId;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllUsersWithUserGroupForStoreHouseReceipt;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetDocTypeForStoreHouseReceipt;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetGenerateCodeForStoreHouseReceiptInsert;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptCarryPriceType;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptCurrencyType;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptType;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptValueType;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptWithId;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceiptConfirm.Commands;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetStorehouseReceiptPayingType;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Commands.DeleteStoreHouseReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Commands.DeleteStoreHouseReceiptPayingTypeMixedDocsMedia;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Commands.DeleteStoreHouseRecieptDocsMedia;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Commands.InsertStoreHouseReceiptPayingTypeMixedDocsMedia;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Commands.InsertStoreHouseRecieptDocsMedia;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Commands.UpdateStoreHouseReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAccountingHeadDefaultForStoreHouseReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetActiveChequePaperWithChequeBookIdForPayingTypeMixed;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllAccountingHeadForStoreHouseReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllChequeBookForPayingTypeMixed;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllStoreHouseReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllStoreHouseRecieptDocsMedia;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseRecieptDocsMediaWithId;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllUsersWithUserGroupForStoreHouseReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetDocTypeForStoreHouseReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetGenerateCodeForStoreHouseReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptCarryPriceType;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptCurrencyType;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptType;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptValueType;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptWithId;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceiptConfirm.Commands.ConfirmStoreHouseReceipt;
using DbLogger.Core.Application;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptPayingTypeMixedDocsMediaWithId;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptPayingTypeMixedDocsMediaWithId;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllStoreHouseReceiptPayingTypeMixedDocsMedia;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllStoreHouseReceiptPayingTypeMixedDocsMedia;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Commands.InsertNewStoreHouseReceiptTemp;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Commands.InsertNewStoreHouseReceiptTemp;
using Accounting.Application.Interface.DateTimeSection;
using Microsoft.AspNetCore.Http;
using AutoMapper;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptWithDetails;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptWithDetails;

namespace Accounting.Application.Services.OtherSection.FacadPattern.StoreHouseReceipt.StoreHouseReceipt;

public class StoreHouseReceiptFacad(IDataBaseContext context, IAdoContext adocontext, IAppLogService appLogService, IDateTimeService dateTimeService,
        IHttpContextAccessor httpContextAccessor, IMapper mapper) : IStoreHouseReceiptFacad
{
    private readonly IDataBaseContext _context = context;
    private readonly IAdoContext _adocontext = adocontext;
    private readonly IAppLogService _appLogService = appLogService;
    private readonly IDateTimeService _dateTimeService = dateTimeService;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IMapper _mapper = mapper;

    //private IInsertNewStoreHouseReceiptService _insertNewStoreHouseReceiptService;
    //public IInsertNewStoreHouseReceiptService insertNewStoreHouseReceiptService
    //{
    //    get
    //    {
    //        return _insertNewStoreHouseReceiptService = _insertNewStoreHouseReceiptService ?? new InsertNewStoreHouseReceiptService(_context, _httpContextAccessor, _dateTimeService);
    //    }
    //}

    private IUpdateStoreHouseReceiptService _updateStoreHouseReceiptService;
    public IUpdateStoreHouseReceiptService updateStoreHouseReceiptService
    {
        get
        {
            return _updateStoreHouseReceiptService = _updateStoreHouseReceiptService ?? new UpdateStoreHouseReceiptService(_context, _httpContextAccessor, _dateTimeService, _mapper);
        }
    }

    private IDeleteStoreHouseReceiptService _deleteStoreHouseReceiptService;
    public IDeleteStoreHouseReceiptService deleteStoreHouseReceiptService
    {
        get
        {
            return _deleteStoreHouseReceiptService = _deleteStoreHouseReceiptService ?? new DeleteStoreHouseReceiptService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IGetAccountingHeadDefaultForStoreHouseReceiptService _getAccountingHeadDefaultForStoreHouseReceiptService;
    public IGetAccountingHeadDefaultForStoreHouseReceiptService getAccountingHeadDefaultForStoreHouseReceiptService
    {
        get
        {
            return _getAccountingHeadDefaultForStoreHouseReceiptService = _getAccountingHeadDefaultForStoreHouseReceiptService ?? new GetAccountingHeadDefaultForStoreHouseReceiptService(_context);
        }
    }

    private IGetStorehouseReceiptPayingTypeService _getStorehouseReceiptPayingTypeService;
    public IGetStorehouseReceiptPayingTypeService getStorehouseReceiptPayingTypeService
    {
        get
        {
            return _getStorehouseReceiptPayingTypeService = _getStorehouseReceiptPayingTypeService ?? new GetStorehouseReceiptPayingTypeService(_context, _appLogService);
        }
    }

    private IGetAllStoreHouseReceiptService _getAllStoreHouseReceiptService;
    public IGetAllStoreHouseReceiptService getAllStoreHouseReceiptService
    {
        get
        {
            return _getAllStoreHouseReceiptService = _getAllStoreHouseReceiptService ?? new GetAllStoreHouseReceiptService(_context, _httpContextAccessor);
        }
    }

    private IGetStoreHouseReceiptWithIdService _getStoreHouseReceiptWithIdService;
    public IGetStoreHouseReceiptWithIdService getStoreHouseReceiptWithIdService
    {
        get
        {
            return _getStoreHouseReceiptWithIdService = _getStoreHouseReceiptWithIdService ?? new GetStoreHouseReceiptWithIdService(_context);
        }
    }

    private IGetGenerateCodeForStoreHouseReceiptInsertService _getGenerateCodeForStoreHouseReceiptInsertService;
    public IGetGenerateCodeForStoreHouseReceiptInsertService getGenerateCodeForStoreHouseReceiptInsertService
    {
        get
        {
            return _getGenerateCodeForStoreHouseReceiptInsertService = _getGenerateCodeForStoreHouseReceiptInsertService ?? new GetGenerateCodeForStoreHouseReceiptInsertService(_context, _appLogService);
        }
    }

    private IGetAllUsersWithUserGroupForStoreHouseReceiptService _getAllUsersWithUserGroupForStoreHouseReceiptService;
    public IGetAllUsersWithUserGroupForStoreHouseReceiptService getAllUsersWithUserGroupForStoreHouseReceiptService
    {
        get
        {
            return _getAllUsersWithUserGroupForStoreHouseReceiptService = _getAllUsersWithUserGroupForStoreHouseReceiptService ?? new GetAllUsersWithUserGroupForStoreHouseReceiptService(_context);
        }
    }

    private IGetStoreHouseReceiptTypeService _getStoreHouseReceiptTypeService;
    public IGetStoreHouseReceiptTypeService getStoreHouseReceiptTypeService
    {
        get
        {
            return _getStoreHouseReceiptTypeService = _getStoreHouseReceiptTypeService ?? new GetStoreHouseReceiptTypeService(_context, _httpContextAccessor);
        }
    }

    private IGetStoreHouseReceiptCurrencyTypeService _getStoreHouseReceiptCurrencyTypeService;
    public IGetStoreHouseReceiptCurrencyTypeService getStoreHouseReceiptCurrencyTypeService
    {
        get
        {
            return _getStoreHouseReceiptCurrencyTypeService = _getStoreHouseReceiptCurrencyTypeService ?? new GetStoreHouseReceiptCurrencyTypeService(_context, _httpContextAccessor);
        }
    }

    private IGetStoreHouseReceiptCarryPriceTypeService _getStoreHouseReceiptCarryPriceTypeService;
    public IGetStoreHouseReceiptCarryPriceTypeService getStoreHouseReceiptCarryPriceTypeService
    {
        get
        {
            return _getStoreHouseReceiptCarryPriceTypeService = _getStoreHouseReceiptCarryPriceTypeService ??
                new GetStoreHouseReceiptCarryPriceTypeService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IGetStoreHouseReceiptValueTypeService _getStoreHouseReceiptValueTypeService;
    public IGetStoreHouseReceiptValueTypeService getStoreHouseReceiptValueTypeService
    {
        get
        {
            return _getStoreHouseReceiptValueTypeService = _getStoreHouseReceiptValueTypeService ?? new GetStoreHouseReceiptValueTypeService(_context, _appLogService);
        }
    }

    private IGetAllAccountingHeadForStoreHouseReceiptService _getAllAccountingHeadForStoreHouseReceiptService;
    public IGetAllAccountingHeadForStoreHouseReceiptService getAllAccountingHeadForStoreHouseReceiptService
    {
        get
        {
            return _getAllAccountingHeadForStoreHouseReceiptService = _getAllAccountingHeadForStoreHouseReceiptService ?? new GetAllAccountingHeadForStoreHouseReceiptService(_context);
        }
    }

    private IConfirmStoreHouseReceiptService _confirmStoreHouseReceiptService;
    public IConfirmStoreHouseReceiptService confirmStoreHouseReceiptService
    {
        get
        {
            return _confirmStoreHouseReceiptService = _confirmStoreHouseReceiptService ??
                                                      new ConfirmStoreHouseReceiptService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IGetDocTypeForStoreHouseReceiptService _getDocTypeForStoreHouseReceiptService;
    public IGetDocTypeForStoreHouseReceiptService getDocTypeForStoreHouseReceiptService
    {
        get
        {
            return _getDocTypeForStoreHouseReceiptService = _getDocTypeForStoreHouseReceiptService ??
                                                            new GetDocTypeForStoreHouseReceiptService(_context, _appLogService);
        }
    }
    private IGetActiveChequePaperWithChequeBookIdForPayingTypeMixedService _getActiveChequePaperWithChequeBookIdForPayingTypeMixedService;
    public IGetActiveChequePaperWithChequeBookIdForPayingTypeMixedService getActiveChequePaperWithChequeBookIdForPayingTypeMixedService
    {
        get
        {
            return _getActiveChequePaperWithChequeBookIdForPayingTypeMixedService = _getActiveChequePaperWithChequeBookIdForPayingTypeMixedService ??
                new GetActiveChequePaperWithChequeBookIdForPayingTypeMixedService(_context, _appLogService);
        }
    }

    private IGetAllChequeBookForPayingTypeMixedService _getAllChequeBookForPayingTypeMixedService;
    public IGetAllChequeBookForPayingTypeMixedService getAllChequeBookForPayingTypeMixedService
    {
        get
        {
            return _getAllChequeBookForPayingTypeMixedService = _getAllChequeBookForPayingTypeMixedService ??
                                                                new GetAllChequeBookForPayingTypeMixedService(_context, _appLogService);
        }
    }
    private IInsertStoreHouseRecieptDocsMediaService _insertStoreHouseRecieptDocsMediaService;
    public IInsertStoreHouseRecieptDocsMediaService insertStoreHouseRecieptDocsMediaService
    {
        get
        {
            return _insertStoreHouseRecieptDocsMediaService = _insertStoreHouseRecieptDocsMediaService ??
                                                              new InsertStoreHouseRecieptDocsMediaService(_context, _httpContextAccessor, _dateTimeService);
        }
    }
    private IDeleteStoreHouseRecieptDocsMediaService _deleteStoreHouseRecieptDocsMediaService;
    public IDeleteStoreHouseRecieptDocsMediaService deleteStoreHouseRecieptDocsMediaService
    {
        get
        {
            return _deleteStoreHouseRecieptDocsMediaService = _deleteStoreHouseRecieptDocsMediaService ??
                                                              new DeleteStoreHouseRecieptDocsMediaService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IGetAllStoreHouseRecieptDocsMediaService _getAllStoreHouseRecieptDocsMediaService;
    public IGetAllStoreHouseRecieptDocsMediaService getAllStoreHouseRecieptDocsMediaService
    {
        get
        {
            return _getAllStoreHouseRecieptDocsMediaService = _getAllStoreHouseRecieptDocsMediaService ??
                                                              new GetAllStoreHouseRecieptDocsMediaService(_context);
        }
    }

    private IGetStoreHouseRecieptDocsMediaWithIdService _getAllStoreHouseRecieptDocsMediaWithIdService;
    public IGetStoreHouseRecieptDocsMediaWithIdService getAllStoreHouseRecieptDocsMediaWithIdService
    {
        get
        {
            return _getAllStoreHouseRecieptDocsMediaWithIdService = _getAllStoreHouseRecieptDocsMediaWithIdService ??
                                                                    new GetStoreHouseRecieptDocsMediaWithIdService(_context);
        }
    }

    private IInsertStoreHouseReceiptPayingTypeMixedDocsMediaService _insertStoreHouseReceiptPayingTypeMixedDocsMediaService;
    public IInsertStoreHouseReceiptPayingTypeMixedDocsMediaService insertStoreHouseReceiptPayingTypeMixedDocsMediaService
    {
        get
        {
            return _insertStoreHouseReceiptPayingTypeMixedDocsMediaService = _insertStoreHouseReceiptPayingTypeMixedDocsMediaService ??
                                                                             new InsertStoreHouseReceiptPayingTypeMixedDocsMediaService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IDeleteStoreHouseReceiptPayingTypeMixedDocsMediaService _deleteStoreHouseReceiptPayingTypeMixedDocsMediaService;
    public IDeleteStoreHouseReceiptPayingTypeMixedDocsMediaService deleteStoreHouseReceiptPayingTypeMixedDocsMediaService
    {
        get
        {
            return _deleteStoreHouseReceiptPayingTypeMixedDocsMediaService = _deleteStoreHouseReceiptPayingTypeMixedDocsMediaService ??
                                                                             new DeleteStoreHouseReceiptPayingTypeMixedDocsMediaService(_context, _httpContextAccessor, _dateTimeService);
        }
    }
    private IGetStoreHouseRecieptDocsMediaWithIdService _getStoreHouseRecieptDocsMediaWithIdService;
    public IGetStoreHouseRecieptDocsMediaWithIdService getStoreHouseRecieptDocsMediaWithIdService
    {
        get
        {
            return _getStoreHouseRecieptDocsMediaWithIdService = _getStoreHouseRecieptDocsMediaWithIdService ??
                                                                 new GetStoreHouseRecieptDocsMediaWithIdService(_context);
        }
    }
    private IGetStoreHouseReceiptPayingTypeMixedDocsMediaWithIdService _getStoreHouseReceiptPayingTypeMixedDocsMediaWithIdService;
    public IGetStoreHouseReceiptPayingTypeMixedDocsMediaWithIdService getStoreHouseReceiptPayingTypeMixedDocsMediaWithIdService
    {
        get
        {
            return _getStoreHouseReceiptPayingTypeMixedDocsMediaWithIdService = _getStoreHouseReceiptPayingTypeMixedDocsMediaWithIdService ??
                new GetStoreHouseReceiptPayingTypeMixedDocsMediaWithIdService(_context);
        }
    }
    private IGetAllStoreHouseReceiptPayingTypeMixedDocsMediaService _getAllStoreHouseReceiptPayingTypeMixedDocsMediaService;
    public IGetAllStoreHouseReceiptPayingTypeMixedDocsMediaService getAllStoreHouseReceiptPayingTypeMixedDocsMediaService
    {
        get
        {
            return _getAllStoreHouseReceiptPayingTypeMixedDocsMediaService = _getAllStoreHouseReceiptPayingTypeMixedDocsMediaService ??
                                                                             new GetAllStoreHouseReceiptPayingTypeMixedDocsMediaService(_context);
        }
    }

    private IInsertNewStoreHouseReceiptTempService _insertNewStoreHouseReceiptTempService;
    public IInsertNewStoreHouseReceiptTempService insertNewStoreHouseReceiptTempService
    {
        get
        {
            return _insertNewStoreHouseReceiptTempService = _insertNewStoreHouseReceiptTempService ??
                                                            new InsertNewStoreHouseReceiptTempService(_context, _dateTimeService, _httpContextAccessor);
        }
    }

    private IGetStoreHouseReceiptWithDetailsService _getStoreHouseReceiptWithDetailsService;
    public IGetStoreHouseReceiptWithDetailsService getStoreHouseReceiptWithDetailsService
    {
        get
        {
            return _getStoreHouseReceiptWithDetailsService = _getStoreHouseReceiptWithDetailsService ?? new GetStoreHouseReceiptWithDetailsService(_context);
        }
    }
}