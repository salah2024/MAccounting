using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.SellFactor;
using Accounting.Application.Interface.SellFactorSection.SellFactorCircular.Commands;
using Accounting.Application.Interface.SellFactorSection.SellFactorCircular.Queries;
using Accounting.Application.Services.SellFactorSection.SellFactorCircular.Commands;
using Accounting.Application.Services.SellFactorSection.SellFactorCircular.Commands.InsertPMStockInPMStockGift;
using Accounting.Application.Services.SellFactorSection.SellFactorCircular.Queries.CheckPMPrizeInPMStock;
using Accounting.Application.Services.SellFactorSection.SellFactorCircular.Queries.GetAllPMStockInPMStockGift;
using Accounting.Application.Services.SellFactorSection.SellFactorCircular.Queries.GetCurrentCircularForSellFactor;
using Accounting.Application.Services.SellFactorSection.SellFactorCircular.Queries.GetCurrentPMCircularInSellFactor;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.SellFactor;

public class CircularInSellFactorFacad(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : ICircularInSellFactorFacad
{
    private IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IDateTimeService _dateTimeService = dateTimeService;

    private IGetCurrentPMCircularInSellFactorService _getCurrentPMCircularInSellFactorService;
    public IGetCurrentPMCircularInSellFactorService getCurrentPMCircularInSellFactorService
    {
        get
        {
            return _getCurrentPMCircularInSellFactorService = _getCurrentPMCircularInSellFactorService ?? new GetCurrentPMCircularInSellFactorService(_context, _dateTimeService);
        }
    }

    private IGetCurrentCircularForSellFactorService _getCurrentCircularForSellFactorService;
    public IGetCurrentCircularForSellFactorService getCurrentCircularForSellFactorService
    {
        get
        {
            return _getCurrentCircularForSellFactorService = _getCurrentCircularForSellFactorService ?? new GetCurrentCircularForSellFactorService(_context, _dateTimeService);
        }
    }

    private ICheckPMPrizeInPMStockService _checkPMPrizeInPMStockService;
    public ICheckPMPrizeInPMStockService checkPMPrizeInPMStockService
    {
        get
        {
            return _checkPMPrizeInPMStockService = _checkPMPrizeInPMStockService ?? new CheckPMPrizeInPMStockService(_context);
        }
    }

    private IInsertPMStockInPMStockGiftService _insertPMStockInPMStockGiftService;
    public IInsertPMStockInPMStockGiftService insertPMStockInPMStockGiftService
    {
        get
        {
            return _insertPMStockInPMStockGiftService = _insertPMStockInPMStockGiftService ?? new InsertPMStockInPMStockGiftService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IGetAllPMStockInPMStockGiftService _getAllPMStockInPMStockGiftService;
    public IGetAllPMStockInPMStockGiftService getAllPMStockInPMStockGiftService
    {
        get
        {
            return _getAllPMStockInPMStockGiftService = _getAllPMStockInPMStockGiftService ?? new GetAllPMStockInPMStockGiftService(_context);
        }
    }

    private IDeletePMStockInPMStockGiftService _deletePMStockInPMStockGiftService;
    public IDeletePMStockInPMStockGiftService deletePMStockInPMStockGiftService
    {
        get
        {
            return _deletePMStockInPMStockGiftService = _deletePMStockInPMStockGiftService ?? new DeletePMStockInPMStockGiftService(_context, _httpContextAccessor, _dateTimeService);
        }
    }
}
