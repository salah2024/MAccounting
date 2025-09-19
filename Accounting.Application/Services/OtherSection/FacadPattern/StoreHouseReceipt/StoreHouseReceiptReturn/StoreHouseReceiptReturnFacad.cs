using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.StoreHouseReceipt.StoreHouseReceiptReturn;
using Accounting.Application.Interface.SellFactorSection.SellFactorReturn.Queries.GetAllSellFactorReturnWithSellFactorId;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Queries.GetAllPMInsertedInSRWithSRRId;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceiptReturn.Commands.DeleteStoreHouseReceiptReturn;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceiptReturn.Commands.StoreHouseReceiptReturnConfirm;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceiptReturn.Commands.StoreHouseReceiptReturnReject;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceiptReturn.Queries.GetAllProductModelInStoreHouseReceiptReturn;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceiptReturn.Queries.GetAllStoreHouseReceiptReturn;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceiptReturn.Queries.GetAllStoreHouseReceiptReturnWithStoreHouseReceiptId;
using Accounting.Application.Services.SellFactorSection.SellFactorReturn.Queries.GetAllSellFactorReturnWithSellFactorId;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Queries.GetAllPMInsertedInSRWithSRRId;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceiptReturn.Commands.DeleteStoreHouseReceiptReturn;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceiptReturn.Commands.StoreHouseReceiptReturnConfirm;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceiptReturn.Commands.StoreHouseReceiptReturnReject;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceiptReturn.Queries.GetAllProductModelInStoreHouseReceiptReturn;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceiptReturn.Queries.GetAllStoreHouseReceiptReturn;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceiptReturn.Queries.GetAllStoreHouseReceiptReturnWithStoreHouseReceiptId;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.OtherSection.FacadPattern.StoreHouseReceipt.StoreHouseReceiptReturn;

public class StoreHouseReceiptReturnFacad(IDataBaseContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IStoreHouseReceiptReturnFacad
{
    private IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IDateTimeService _dateTimeService = dateTimeService;
    private readonly IMapper _mapper = mapper;


    private IGetAllStoreHouseReceiptReturnWithStoreHouseReceiptIdService _getAllStoreHouseReceiptReturnWithStoreHouseReceiptIdService;
    public IGetAllStoreHouseReceiptReturnWithStoreHouseReceiptIdService getAllStoreHouseReceiptReturnWithStoreHouseReceiptIdService
    {
        get
        {
            return _getAllStoreHouseReceiptReturnWithStoreHouseReceiptIdService = _getAllStoreHouseReceiptReturnWithStoreHouseReceiptIdService ??
                new GetAllStoreHouseReceiptReturnWithStoreHouseReceiptIdService(_context);
        }
    }

    private IGetAllStoreHouseReceiptReturnService _getAllStoreHouseReceiptReturnService;
    public IGetAllStoreHouseReceiptReturnService getAllStoreHouseReceiptReturnService
    {
        get
        {
            return _getAllStoreHouseReceiptReturnService = _getAllStoreHouseReceiptReturnService ??
                new GetAllStoreHouseReceiptReturnService(_context);
        }
    }

    private IGetAllProductModelInStoreHouseReceiptReturnService _getAllProductModelInStoreHouseReceiptReturnService;
    public IGetAllProductModelInStoreHouseReceiptReturnService getAllProductModelInStoreHouseReceiptReturnService
    {
        get
        {
            return _getAllProductModelInStoreHouseReceiptReturnService = _getAllProductModelInStoreHouseReceiptReturnService ??
                new GetAllProductModelInStoreHouseReceiptReturnService(_context);
        }
    }

    private IDeleteStoreHouseReceiptReturnService _deleteStoreHouseReceiptReturnService;
    public IDeleteStoreHouseReceiptReturnService deleteStoreHouseReceiptReturnService
    {
        get
        {
            return _deleteStoreHouseReceiptReturnService = _deleteStoreHouseReceiptReturnService ??
                new DeleteStoreHouseReceiptReturnService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IStoreHouseReceiptReturnConfirmService _storeHouseReceiptReturnConfirmService;
    public IStoreHouseReceiptReturnConfirmService storeHouseReceiptReturnConfirmService
    {
        get
        {
            return _storeHouseReceiptReturnConfirmService = _storeHouseReceiptReturnConfirmService ??
                new StoreHouseReceiptReturnConfirmService(_context, _mapper, _httpContextAccessor, _dateTimeService);
        }
    }

    private IStoreHouseReceiptReturnRejectService _storeHouseReceiptReturnRejectService;
    public IStoreHouseReceiptReturnRejectService storeHouseReceiptReturnRejectService
    {
        get
        {
            return _storeHouseReceiptReturnRejectService = _storeHouseReceiptReturnRejectService ??
                new StoreHouseReceiptReturnRejectService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IGetAllPMInsertedInSRWithSRRIdService _getAllPMInsertedInSRWithSRRIdService;
    public IGetAllPMInsertedInSRWithSRRIdService getAllPMInsertedInSRWithSRRIdService
    {
        get
        {
            return _getAllPMInsertedInSRWithSRRIdService = _getAllPMInsertedInSRWithSRRIdService ??
                new GetAllPMInsertedInSRWithSRRIdService(_context, _httpContextAccessor, _dateTimeService);
        }
    }
}
