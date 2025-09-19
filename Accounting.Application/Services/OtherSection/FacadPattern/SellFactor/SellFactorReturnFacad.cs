using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.SellFactor;
using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactorReturn.Queries.GetAllPMInsertedInSFWithSFRId;
using Accounting.Application.Interface.SellFactorSection.SellFactorReturn.Commands.DeleteSellFactorReturn;
using Accounting.Application.Interface.SellFactorSection.SellFactorReturn.Commands.SellFactorReturnConfirm;
using Accounting.Application.Interface.SellFactorSection.SellFactorReturn.Commands.SellFactorReturnReject;
using Accounting.Application.Interface.SellFactorSection.SellFactorReturn.Queries.GetAllProductModelInSellFactorReturn;
using Accounting.Application.Interface.SellFactorSection.SellFactorReturn.Queries.GetAllSellFactorReturn;
using Accounting.Application.Interface.SellFactorSection.SellFactorReturn.Queries.GetAllSellFactorReturnWithSellFactorId;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactorReturn.Queries.GetAllPMInsertedInSFWithSFRId;
using Accounting.Application.Services.SellFactorSection.SellFactorReturn.Commands.DeleteSellFactorReturn;
using Accounting.Application.Services.SellFactorSection.SellFactorReturn.Commands.SellFactorReturnConfirm;
using Accounting.Application.Services.SellFactorSection.SellFactorReturn.Commands.SellFactorReturnReject;
using Accounting.Application.Services.SellFactorSection.SellFactorReturn.Queries.GetAllProductModelInSellFactorReturn;
using Accounting.Application.Services.SellFactorSection.SellFactorReturn.Queries.GetAllSellFactorReturn;
using Accounting.Application.Services.SellFactorSection.SellFactorReturn.Queries.GetAllSellFactorReturnWithSellFactorId;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.SellFactor;

public class SellFactorReturnFacad(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : ISellFactorReturnFacad
{
    private IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IDateTimeService _dateTimeService = dateTimeService;

    private IGetAllSellFactorReturnService _getAllSellFactorReturnService;
    public IGetAllSellFactorReturnService getAllSellFactorReturnService
    {
        get
        {
            return _getAllSellFactorReturnService = _getAllSellFactorReturnService ?? new GetAllSellFactorReturnService(_context);
        }
    }

    private ISellFactorReturnConfirmService _sellFactorReturnConfirmService;
    public ISellFactorReturnConfirmService sellFactorReturnConfirmService
    {
        get
        {
            return _sellFactorReturnConfirmService = _sellFactorReturnConfirmService ?? new SellFactorReturnConfirmService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private ISellFactorReturnRejectService _sellFactorReturnRejectService;
    public ISellFactorReturnRejectService sellFactorReturnRejectService
    {
        get
        {
            return _sellFactorReturnRejectService = _sellFactorReturnRejectService ?? new SellFactorReturnRejectService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IGetAllProductModelInSellFactorReturnService _getAllProductModelInSellFactorReturnService;
    public IGetAllProductModelInSellFactorReturnService getAllProductModelInSellFactorReturnService
    {
        get
        {
            return _getAllProductModelInSellFactorReturnService = _getAllProductModelInSellFactorReturnService ??
                new GetAllProductModelInSellFactorReturnService(_context);
        }
    }

    private IGetAllSellFactorReturnWithSellFactorIdService _getAllSellFactorReturnWithSellFactorIdService;
    public IGetAllSellFactorReturnWithSellFactorIdService getAllSellFactorReturnWithSellFactorIdService
    {
        get
        {
            return _getAllSellFactorReturnWithSellFactorIdService = _getAllSellFactorReturnWithSellFactorIdService ??
                new GetAllSellFactorReturnWithSellFactorIdService(_context);
        }
    }

    private IGetAllPMInsertedInSFWithSFRIdService _getAllPMInsertedInSFWithSFRIdService;
    public IGetAllPMInsertedInSFWithSFRIdService getAllPMInsertedInSFWithSFRIdService
    {
        get
        {
            return _getAllPMInsertedInSFWithSFRIdService = _getAllPMInsertedInSFWithSFRIdService ??
                new GetAllPMInsertedInSFWithSFRIdService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IDeleteSellFactorReturnService _deleteSellFactorReturnService;
    public IDeleteSellFactorReturnService deleteSellFactorReturnService
    {
        get
        {
            return _deleteSellFactorReturnService = _deleteSellFactorReturnService ??
                new DeleteSellFactorReturnService(_context, _httpContextAccessor, _dateTimeService);
        }
    }
}
