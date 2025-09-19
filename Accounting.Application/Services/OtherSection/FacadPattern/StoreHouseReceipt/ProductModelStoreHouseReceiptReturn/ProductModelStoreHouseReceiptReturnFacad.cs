using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.StoreHouseReceipt.ProductModelStoreHouseReceiptReturn;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Commands.InsertNewProductModelStoreHouseReceipt;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Commands.InsertNewProductModelStoreHouseReceiptReturn;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Commands.UpdateProductModelStoreHouseReceiptReturn;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Queries.GetAllPMInsertedInSHRForStoreHouseReceiptReturn;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Queries.GetAllPMInStoreHouseReceiptReturn;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Commands.InsertNewProductModelStoreHouseReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Commands.InsertNewProductModelStoreHouseReceiptReturn;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Commands.UpdateProductModelStoreHouseReceiptReturn;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Queries.GetAllPMInsertedInSFForStoreHouseReceiptReturn;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Queries.GetAllPMInStoreHouseReceiptReturn;
using AutoMapper;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.OtherSection.FacadPattern.StoreHouseReceipt.ProductModelStoreHouseReceiptReturn;

public class ProductModelStoreHouseReceiptReturnFacad(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService, IMapper mapper)
    : IProductModelStoreHouseReceiptReturnFacad
{
    private readonly IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IDateTimeService _dateTimeService = dateTimeService;
    private readonly IMapper _mapper = mapper;

    private IInsertNewProductModelStoreHouseReceiptReturnService _insertNewProductModelStoreHouseReceiptReturnService;
    public IInsertNewProductModelStoreHouseReceiptReturnService insertNewProductModelStoreHouseReceiptReturnService
    {
        get
        {
            return _insertNewProductModelStoreHouseReceiptReturnService = _insertNewProductModelStoreHouseReceiptReturnService ?? new InsertNewProductModelStoreHouseReceiptReturnService(_context, _httpContextAccessor, _dateTimeService, _mapper);
        }
    }

    private IUpdateProductModelStoreHouseReceiptReturnService _updateProductModelStoreHouseReceiptReturnService;
    public IUpdateProductModelStoreHouseReceiptReturnService updateProductModelStoreHouseReceiptReturnService
    {
        get
        {
            return _updateProductModelStoreHouseReceiptReturnService = _updateProductModelStoreHouseReceiptReturnService ?? new UpdateProductModelStoreHouseReceiptReturnService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IGetAllPMInsertedInSHRForStoreHouseReceiptReturnService _getAllPMInsertedInSHRForStoreHouseReceiptReturnService;
    public IGetAllPMInsertedInSHRForStoreHouseReceiptReturnService getAllPMInsertedInSHRForStoreHouseReceiptReturnService
    {
        get
        {
            return _getAllPMInsertedInSHRForStoreHouseReceiptReturnService = _getAllPMInsertedInSHRForStoreHouseReceiptReturnService ?? new GetAllPMInsertedInSHRForStoreHouseReceiptReturnService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IGetAllPMInStoreHouseReceiptReturnService _getAllPMInStoreHouseReceiptReturnService;
    public IGetAllPMInStoreHouseReceiptReturnService getAllPMInStoreHouseReceiptReturnService
    {
        get
        {
            return _getAllPMInStoreHouseReceiptReturnService = _getAllPMInStoreHouseReceiptReturnService ?? new GetAllPMInStoreHouseReceiptReturnService(_context,_httpContextAccessor);
        }
    }
}
