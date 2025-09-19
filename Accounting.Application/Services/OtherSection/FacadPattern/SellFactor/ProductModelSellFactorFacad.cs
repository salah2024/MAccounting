using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Commands.InsertNewProductModelSellFactor;
using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Queries.GetAllCategoryForProductModelSellFactor;
using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Queries.GetAllOffTypeForProductModelSellFactorInsert;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllCategoryForProductModelSellFactor;
using DbLogger.Core.Application;
using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Queries.GetAllUnitProductForProductModelSellFactor;
using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Queries.GetAllVisitorPoorsantForProductModelSellFactorInsert;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllOffTypeForProductModelSellFactorInsert;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllUnitProductForProductModelSellFactor;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllVisitorPoorsantForProductModelSellFactorInsert;
using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Queries.GetAllProductModelFromProductModelStock;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllProductModelFromProductModelStock;
using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Queries.GetAllBrandForProductModelSellFactor;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllBrandForProductModelSellFactor;
using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Queries.GetAllSellPricesProductModelForSellFactor;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllSellPricesProductModelForSellFactor;
using Accounting.Application.Interface.OtherSection.FacadPattern.SellFactor;
using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Queries.GetAllProductModelInsertedInSellFactor;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllProductModelInsertedInSellFactor;
using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Queries.GetProductModelSellFactorWithId;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetProductModelSellFactorWithId;
using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Commands.UpdateProductModelSellFactor;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Commands.UpdateProductModelSellFactor;
using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Commands.DeleteProductModelSellFactor;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Commands.DeleteProductModelSellFactor;
using Microsoft.AspNetCore.Http;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Commands.InsertNewProductModelStockSellFactor;
using AutoMapper;

namespace Accounting.Application.Services.OtherSection.FacadPattern.SellFactor;

public class ProductModelSellFactorFacad : IProductModelSellFactorFacad
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IDateTimeService _dateTimeService;
    private readonly IMapper _mapper;
    public ProductModelSellFactorFacad(IDataBaseContext context, IAppLogService appLogService, IHttpContextAccessor httpContextAccessor,
        IDateTimeService dateTimeService, IMapper mapper)
    {
        _context = context;
        _appLogService = appLogService;
        _httpContextAccessor = httpContextAccessor;
        _dateTimeService = dateTimeService;
        _mapper = mapper;

    }
    private IGetAllCategoryForProductModelSellFactorService _GetAllCategoryForProductModelSellFactorService;
    public IGetAllCategoryForProductModelSellFactorService GetAllCategoryForProductModelSellFactorService
    {
        get
        {
            return _GetAllCategoryForProductModelSellFactorService =
                _GetAllCategoryForProductModelSellFactorService ??
                new GetAllCategoryForProductModelSellFactorService(_context, _httpContextAccessor);
        }
    }

    private IGetAllOffTypeForProductModelSellFactorInsertService
        _GetAllOffTypeForProductModelSellFactorInsertService;
    public IGetAllOffTypeForProductModelSellFactorInsertService GetAllOffTypeForProductModelSellFactorInsertService
    {
        get
        {
            return _GetAllOffTypeForProductModelSellFactorInsertService =
                _GetAllOffTypeForProductModelSellFactorInsertService ??
                new GetAllOffTypeForProductModelSellFactorInsertService(_context, _httpContextAccessor);
        }
    }

    private IGetAllVisitorPoorsantTypeForProductModelSellFactorInsertService
        _getAllVisitorPoorsantForProductModelSellFactorInsertService;
    public IGetAllVisitorPoorsantTypeForProductModelSellFactorInsertService getAllVisitorPoorsantForProductModelSellFactorInsertService
    {
        get
        {
            return _getAllVisitorPoorsantForProductModelSellFactorInsertService =
                _getAllVisitorPoorsantForProductModelSellFactorInsertService ??
                new GetAllVisitorPoorsantTypeForProductModelSellFactorInsertService(_context, _httpContextAccessor);
        }
    }

    private IInsertNewProductModelStockSellFactorService _InsertNewProductModelSellFactorService;
    public IInsertNewProductModelStockSellFactorService InsertNewProductModelSellFactorService
    {
        get
        {
            return _InsertNewProductModelSellFactorService = _InsertNewProductModelSellFactorService ??
                                                             new InsertNewProductModelStockSellFactorService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IGetAllUnitProductForProductModelSellFactorService _GetAllUnitProductForProductModelSellFactorService;
    public IGetAllUnitProductForProductModelSellFactorService GetAllUnitProductForProductModelSellFactorService
    {
        get
        {
            return _GetAllUnitProductForProductModelSellFactorService =
                _GetAllUnitProductForProductModelSellFactorService ??
                new GetAllUnitProductForProductModelSellFactorService(_context, _httpContextAccessor);
        }
    }
    private IGetAllProductModelFromProductModelStockService _getAllProductModelFromProductModelStockService;
    public IGetAllProductModelFromProductModelStockService getAllProductModelFromProductModelStockService
    {
        get
        {
            return _getAllProductModelFromProductModelStockService = _getAllProductModelFromProductModelStockService ??
                                                                     new GetAllProductModelFromProductModelStockService(_context, _httpContextAccessor);
        }
    }
    private IGetAllBrandForProductModelSellFactorService _getAllBrandForProductModelSellFactorService;
    public IGetAllBrandForProductModelSellFactorService getAllBrandForProductModelSellFactorService
    {
        get
        {
            return _getAllBrandForProductModelSellFactorService = _getAllBrandForProductModelSellFactorService ?? new GetAllBrandForProductModelSellFactorService(_context, _httpContextAccessor);
        }
    }
    private IGetAllSellPricesProductModelForSellFactorService _getAllSellPricesProductModelForSellFactorService;
    public IGetAllSellPricesProductModelForSellFactorService getAllSellPricesProductModelForSellFactorService
    {
        get
        {
            return _getAllSellPricesProductModelForSellFactorService = _getAllSellPricesProductModelForSellFactorService ?? new GetAllSellPricesProductModelForSellFactorService(_context);
        }
    }

    private IGetAllProductModelInsertedInSellFactorService _getAllProductModelInsertedInSellFactorService;
    public IGetAllProductModelInsertedInSellFactorService getAllProductModelInsertedInSellFactorService
    {
        get
        {
            return _getAllProductModelInsertedInSellFactorService = _getAllProductModelInsertedInSellFactorService ?? new GetAllProductModelInsertedInSellFactorService(_context, _httpContextAccessor);
        }
    }

    private IInsertNewProductModelStockSellFactorService _insertNewProductModelStockSellFactorService;
    public IInsertNewProductModelStockSellFactorService insertNewProductModelStockSellFactorService
    {
        get
        {
            return _insertNewProductModelStockSellFactorService = _insertNewProductModelStockSellFactorService ?? new InsertNewProductModelStockSellFactorService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IGetProductModelSellFactorWithIdService _getProductModelSellFactorWithIdService;
    public IGetProductModelSellFactorWithIdService getProductModelSellFactorWithIdService
    {
        get
        {
            return _getProductModelSellFactorWithIdService = _getProductModelSellFactorWithIdService ?? new GetProductModelSellFactorWithIdService(_context, _httpContextAccessor);
        }
    }

    private IUpdateProductModelSellFactorService _updateProductModelSellFactorService;
    public IUpdateProductModelSellFactorService updateProductModelSellFactorService
    {
        get
        {
            return _updateProductModelSellFactorService = _updateProductModelSellFactorService ?? new UpdateProductModelSellFactorService(_context, _httpContextAccessor, _dateTimeService, _mapper);
        }
    }

    private IDeleteProductModelSellFactorService _deleteProductModelSellFactorService;
    public IDeleteProductModelSellFactorService deleteProductModelSellFactorService
    {
        get
        {
            return _deleteProductModelSellFactorService = _deleteProductModelSellFactorService ?? new DeleteProductModelSellFactorService(_context);
        }
    }
}