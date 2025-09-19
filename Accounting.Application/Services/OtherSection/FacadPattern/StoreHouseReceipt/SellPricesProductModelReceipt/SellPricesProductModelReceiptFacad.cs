using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.ProductModelStoreHouseReceipt.SellPricesProductModelReceipt;
using Accounting.Application.Interface.StoreHouseReceiptSection.SellPricesProductModelReceipt.Commands.DeleteSellPricesProductModelReceipt;
using Accounting.Application.Interface.StoreHouseReceiptSection.SellPricesProductModelReceipt.Commands.InsertNewSellPricesProductModelReceipt;
using Accounting.Application.Interface.StoreHouseReceiptSection.SellPricesProductModelReceipt.Commands.UpdateSellPricesProductModelReceipt;
using Accounting.Application.Interface.StoreHouseReceiptSection.SellPricesProductModelReceipt.Queries.GetAllSellPricesProductModelReceipt;
using Accounting.Application.Interface.StoreHouseReceiptSection.SellPricesProductModelReceipt.Queries.GetCurrencyTypeForSellPricesProductModelReceipt;
using Accounting.Application.Interface.StoreHouseReceiptSection.SellPricesProductModelReceipt.Queries.GetRangesSellPriceForSellPricesProductModelReceipt;
using Accounting.Application.Interface.StoreHouseReceiptSection.SellPricesProductModelReceipt.Queries.GetRangesSellPriceForSPPMRWithParentRange;
using Accounting.Application.Interface.StoreHouseReceiptSection.SellPricesProductModelReceipt.Queries.GetSellPricesProductModelReceiptWithId;
using Accounting.Application.Services.StoreHouseReceiptSection.SellPricesProductModelReceipt.Commands.DeleteSellPricesProductModelReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.SellPricesProductModelReceipt.Commands.InsertNewSellPricesProductModelReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.SellPricesProductModelReceipt.Commands.UpdateSellPricesProductModelReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.SellPricesProductModelReceipt.Queries.GetAllSellPricesProductModelReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.SellPricesProductModelReceipt.Queries.GetCurrencyTypeForSellPricesProductModelReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.SellPricesProductModelReceipt.Queries.GetRangesSellPriceForSellPricesProductModelReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.SellPricesProductModelReceipt.Queries.GetRangesSellPriceForSPPMRWithParentRange;
using Accounting.Application.Services.StoreHouseReceiptSection.SellPricesProductModelReceipt.Queries.GetSellPricesProductModelReceiptWithId;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.ProductModelStoreHouseReceipt.SellPricesProductModelReceipt;



public class SellPricesProductModelReceiptFacad : ISellPricesProductModelReceiptFacad
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IDateTimeService _dateTimeService;
    public SellPricesProductModelReceiptFacad(IDataBaseContext context, IAppLogService appLogService, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService)
    {
        _context = context;
        _appLogService = appLogService;
        _httpContextAccessor = httpContextAccessor;
        _dateTimeService = dateTimeService;
    }
    private IInsertNewSellPricesProductModelReceiptService _insertNewSellPricesProductModelReceiptService;
    public IInsertNewSellPricesProductModelReceiptService insertNewSellPricesProductModelReceiptService
    {
        get
        {
            return _insertNewSellPricesProductModelReceiptService = _insertNewSellPricesProductModelReceiptService ?? new InsertNewSellPricesProductModelReceiptService(_context, _httpContextAccessor, _dateTimeService);
        }
    }
    private IDeleteSellPricesProductModelReceiptService _deleteSellPricesProductModelReceiptService;
    public IDeleteSellPricesProductModelReceiptService deleteSellPricesProductModelReceiptService
    {
        get
        {
            return _deleteSellPricesProductModelReceiptService = _deleteSellPricesProductModelReceiptService ?? new DeleteSellPricesProductModelReceiptService(_context, _appLogService);
        }
    }
    private IUpdateSellPricesProductModelReceiptService _updateSellPricesProductModelReceiptService;
    public IUpdateSellPricesProductModelReceiptService updateSellPricesProductModelReceiptService
    {
        get
        {
            return _updateSellPricesProductModelReceiptService = _updateSellPricesProductModelReceiptService ?? new UpdateSellPricesProductModelReceiptService(_context, _appLogService);
        }
    }
    private IGetRangesSellPriceForSellPricesProductModelReceiptService _getRangesSellPriceForSellPricesProductModelReceiptService;
    public IGetRangesSellPriceForSellPricesProductModelReceiptService getRangesSellPriceForSellPricesProductModelReceiptService
    {
        get
        {
            return _getRangesSellPriceForSellPricesProductModelReceiptService = _getRangesSellPriceForSellPricesProductModelReceiptService ?? new GetRangesSellPriceForSellPricesProductModelReceiptService(_context, _appLogService);
        }
    }

    private IGetCurrencyTypeForSellPricesProductModelReceiptService _getCurrencyTypeForSellPricesProductModelReceiptService;
    public IGetCurrencyTypeForSellPricesProductModelReceiptService getCurrencyTypeForSellPricesProductModelReceiptService
    {
        get
        {
            return _getCurrencyTypeForSellPricesProductModelReceiptService = _getCurrencyTypeForSellPricesProductModelReceiptService ?? new GetCurrencyTypeForSellPricesProductModelReceiptService(_context, _appLogService);
        }
    }
    private IGetAllSellPricesProductModelReceiptService _getAllSellPricesProductModelReceiptService;
    public IGetAllSellPricesProductModelReceiptService getAllSellPricesProductModelReceiptService
    {
        get
        {
            return _getAllSellPricesProductModelReceiptService = _getAllSellPricesProductModelReceiptService ?? new GetAllSellPricesProductModelReceiptService(_context, _appLogService);
        }
    }

    private IGetSellPricesProductModelReceiptWithIdService _getSellPricesProductModelReceiptWithIdService;
    public IGetSellPricesProductModelReceiptWithIdService getSellPricesProductModelReceiptWithIdService
    {
        get
        {
            return _getSellPricesProductModelReceiptWithIdService = _getSellPricesProductModelReceiptWithIdService ?? new GetSellPricesProductModelReceiptWithIdService(_context, _appLogService);
        }
    }

    private IGetRangesSellPriceForSPPMRWithParentRangeService _getRangesSellPriceForSPPMRWithParentRangeService;
    public IGetRangesSellPriceForSPPMRWithParentRangeService getRangesSellPriceForSPPMRWithParentRangeService
    {
        get
        {
            return _getRangesSellPriceForSPPMRWithParentRangeService = _getRangesSellPriceForSPPMRWithParentRangeService ?? new GetRangesSellPriceForSPPMRWithParentRangeService(_context, _appLogService);
        }
    }
}