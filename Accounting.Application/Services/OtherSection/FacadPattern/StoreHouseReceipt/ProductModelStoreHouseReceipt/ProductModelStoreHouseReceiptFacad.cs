using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.ProductModelStoreHouseReceipt.ProductModelStoreHouseReceipt;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Commands.DeleteProductModelStoreHouseReceipt;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Commands.InsertNewProductModelStoreHouseReceipt;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Commands.UpdateCarryPriceProductModelSHR;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Commands.UpdateProductModelStoreHouseReceipt;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetAllBrandForProductModelStoreHouseReceipt;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetAllProductAndProductModelForPMSHR;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetAllProductForPMSHR;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetAllProductModelStoreHouseReceipt;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetCategoryForPMSHR;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetPercentOrCurrencyForInsertPMSHR;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetProductModelForPMSHR;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetProductModelStoreHouseReceiptWithId;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetTaxAndTollForInsertPMSHR;
using Accounting.Application.Interface.StoreHouseReceiptSection.PropertySubPropertyForPMSHR.Queries.GetPropertySubPropertyForPMSHR;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Commands.DeleteProductModelStoreHouseReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Commands.InsertNewProductModelStoreHouseReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Commands.UpdateCarryPriceProductModelSHR;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Commands.UpdateProductModelStoreHouseReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetAllBrandForProductModelStoreHouseReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetAllProductAndProductModelForPMSHR;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetAllProductForPMSHR;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetAllProductModelStoreHouseReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetCategoryForPMSHR;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetPercentOrCurrencyForInsertPMSHR;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetProductModelForPMSHR;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetProductModelStoreHouseReceiptWithId;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetPropertySubPropertyForPMSHR;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetTaxAndTollForInsertPMSHR;
using AutoMapper;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.ProductModelStoreHouseReceipt.ProductModelStoreHouseReceipt;



public class ProductModelStoreHouseReceiptFacad : IProductModelStoreHouseReceiptFacad
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IDateTimeService _dateTimeService;
    private readonly IMapper _mapper;

    public ProductModelStoreHouseReceiptFacad(IDataBaseContext context, IAppLogService appLogService,
        IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService, IMapper mapper)
    {
        _context = context;
        _appLogService = appLogService;
        _httpContextAccessor = httpContextAccessor;
        _dateTimeService = dateTimeService;
        _mapper = mapper;
    }
    private IInsertNewProductModelStoreHouseReceiptService _insertNewProductModelStoreHouseReceiptService;
    public IInsertNewProductModelStoreHouseReceiptService insertNewProductModelStoreHouseReceiptService
    {
        get
        {
            return _insertNewProductModelStoreHouseReceiptService = _insertNewProductModelStoreHouseReceiptService ?? new InsertNewProductModelStoreHouseReceiptService(_context, _httpContextAccessor, _dateTimeService);
        }
    }
    private IUpdateProductModelStoreHouseReceiptService _updateProductModelStoreHouseReceiptService;
    public IUpdateProductModelStoreHouseReceiptService updateProductModelStoreHouseReceiptService
    {
        get
        {
            return _updateProductModelStoreHouseReceiptService = _updateProductModelStoreHouseReceiptService ?? new UpdateProductModelStoreHouseReceiptService(_context, _dateTimeService, _httpContextAccessor, _mapper);
        }
    }
    private IDeleteProductModelStoreHouseReceiptService _deleteProductModelStoreHouseReceiptService;
    public IDeleteProductModelStoreHouseReceiptService deleteProductModelStoreHouseReceiptService
    {
        get
        {
            return _deleteProductModelStoreHouseReceiptService = _deleteProductModelStoreHouseReceiptService ?? new DeleteProductModelStoreHouseReceiptService(_context, _dateTimeService, _httpContextAccessor);
        }
    }

    private IGetPropertySubPropertyForPMSHRService _getPropertySubPropertyForPMSHRService;
    public IGetPropertySubPropertyForPMSHRService getPropertySubPropertyForPMSHRService
    {
        get
        {
            return _getPropertySubPropertyForPMSHRService = _getPropertySubPropertyForPMSHRService ?? new GetPropertySubPropertyForPMSHRService(_context, _appLogService);
        }
    }
    private IGetAllProductModelStoreHouseReceiptService _getAllProductModelStoreHouseReceiptService;
    public IGetAllProductModelStoreHouseReceiptService getAllProductModelStoreHouseReceiptService
    {
        get
        {
            return _getAllProductModelStoreHouseReceiptService = _getAllProductModelStoreHouseReceiptService ?? new GetAllProductModelStoreHouseReceiptService(_context, _httpContextAccessor);
        }
    }

    private IGetProductModelStoreHouseReceiptWithIdService _getProductModelStoreHouseReceiptWithIdService;
    public IGetProductModelStoreHouseReceiptWithIdService getProductModelStoreHouseReceiptWithIdService
    {
        get
        {
            return _getProductModelStoreHouseReceiptWithIdService = _getProductModelStoreHouseReceiptWithIdService ?? new GetProductModelStoreHouseReceiptWithIdService(_context, _httpContextAccessor);
        }
    }

    private IGetCategoryForPMSHRService _getCategoryForPMSHRService;
    public IGetCategoryForPMSHRService getCategoryForPMSHRService
    {
        get
        {
            return _getCategoryForPMSHRService = _getCategoryForPMSHRService ?? new GetCategoryForPMSHRService(_context, _httpContextAccessor);
        }
    }

    private IGetAllProductForPMSHRService _getAllProductForPMSHRService;
    public IGetAllProductForPMSHRService getAllProductForPMSHRService
    {
        get
        {
            return _getAllProductForPMSHRService = _getAllProductForPMSHRService ?? new GetAllProductForPMSHRService(_context);
        }
    }

    private IGetProductModelForPMSHRService _getProductModelForPMSHRService;
    public IGetProductModelForPMSHRService getProductModelForPMSHRService
    {
        get
        {
            return _getProductModelForPMSHRService = _getProductModelForPMSHRService ?? new GetProductModelForPMSHRService(_context, _appLogService);
        }
    }

    private IGetAllProductAndProductModelForPMSHRService _getAllProductAndProductModelForPMSHRService;
    public IGetAllProductAndProductModelForPMSHRService getAllProductAndProductModelForPMSHRService
    {
        get
        {
            return _getAllProductAndProductModelForPMSHRService = _getAllProductAndProductModelForPMSHRService ?? new GetAllProductAndProductModelForPMSHRService(_context, _httpContextAccessor);
        }
    }

    private IGetTaxAndTollForInsertPMSHRService _getTaxAndTollForInsertPMSHRService;
    public IGetTaxAndTollForInsertPMSHRService getTaxAndTollForInsertPMSHRService
    {
        get
        {
            return _getTaxAndTollForInsertPMSHRService = _getTaxAndTollForInsertPMSHRService ?? new GetTaxAndTollForInsertPMSHRService(_context);
        }
    }

    private IGetPercentOrCurrencyForInsertPMSHRService _getPercentOrCurrencyForInsertPMSHRService;
    public IGetPercentOrCurrencyForInsertPMSHRService getPercentOrCurrencyForInsertPMSHRService
    {
        get
        {
            return _getPercentOrCurrencyForInsertPMSHRService = _getPercentOrCurrencyForInsertPMSHRService ?? new GetPercentOrCurrencyForInsertPMSHRService(_context);
        }
    }

    private IGetAllBrandForProductModelStoreHouseReceiptService _getAllBrandForProductModelStoreHouseReceiptService;
    public IGetAllBrandForProductModelStoreHouseReceiptService getAllBrandForProductModelStoreHouseReceiptService
    {
        get
        {
            return _getAllBrandForProductModelStoreHouseReceiptService = _getAllBrandForProductModelStoreHouseReceiptService ??
                new GetAllBrandForProductModelStoreHouseReceiptService(_context, _httpContextAccessor);
        }
    }

    private IUpdateCarryPriceProductModelSHRService _updateCarryPriceProductModelSHRService;
    public IUpdateCarryPriceProductModelSHRService updateCarryPriceProductModelSHRService
    {
        get
        {
            return _updateCarryPriceProductModelSHRService = _updateCarryPriceProductModelSHRService ?? new UpdateCarryPriceProductModelSHRService(_context, _dateTimeService);
        }
    }
}