using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Store.ProductModelStock;
using Accounting.Application.Interface.Store.ProductModelStock.Commands.DeleteProductModelStockOffInDate;
using Accounting.Application.Interface.Store.ProductModelStock.Commands.DeleteProductModelStockOffInDateDetailsGift;
using Accounting.Application.Interface.Store.ProductModelStock.Commands.DeleteProductModelStockOffInDateDetailsOff;
using Accounting.Application.Interface.Store.ProductModelStock.Commands.InsertProductModelStock;
using Accounting.Application.Interface.Store.ProductModelStock.Commands.StoreInsertProductModelOffForPMStock;
using Accounting.Application.Interface.Store.ProductModelStock.Commands.StoreUpdateProductModelStock;
using Accounting.Application.Interface.Store.ProductModelStock.Queries.GetAllProductModelPropertySubPropertyForUpdatePMStock;
using Accounting.Application.Interface.Store.ProductModelStock.Queries.GetAllProductModelStock;
using Accounting.Application.Interface.Store.ProductModelStock.Queries.GetAllProductModelWithCategoryIdForInsertProductModelStock;
using Accounting.Application.Interface.Store.ProductModelStock.Queries.GetBrandForInsertProductModelStock;
using Accounting.Application.Interface.Store.ProductModelStock.Queries.GetCategoryForInsertProductModelStock;
using Accounting.Application.Interface.Store.ProductModelStock.Queries.GetProductModelMediaWithIdForPMS;
using Accounting.Application.Interface.Store.ProductModelStock.Queries.GetStorehouseForInsertProductModelStock;
using Accounting.Application.Interface.Store.ProductModelStock.Queries.GetUnitForInsertProductModelStock;
using Accounting.Application.Interface.Store.ProductModelStock.Queries.StoreGetAllUnitsForInsertProductModelStockGift;
using Accounting.Application.Interface.Store.ProductModelStock.Queries.StoreGetProductModelStockWithId;
using Accounting.Application.Interface.Store.ProductModelStock.Queries.StoreGetUnitForInsertProductModelStockOff;
using Accounting.Application.Interface.Store.ProductModelStock.Queries.StoreGetValueTypeForProductModelStockOff;
using Accounting.Application.Services.Store.ProductModelStock.Commands.DeleteProductModelStockOffInDate;
using Accounting.Application.Services.Store.ProductModelStock.Commands.DeleteProductModelStockOffInDateDetailsGift;
using Accounting.Application.Services.Store.ProductModelStock.Commands.DeleteProductModelStockOffInDateDetailsOff;
using Accounting.Application.Services.Store.ProductModelStock.Commands.InsertProductModelStock;
using Accounting.Application.Services.Store.ProductModelStock.Commands.StoreInsertProductModelOffForPMStock;
using Accounting.Application.Services.Store.ProductModelStock.Commands.StoreUpdateProductModelStock;
using Accounting.Application.Services.Store.ProductModelStock.Queries.GetAllProductModelPropertySubPropertyForUpdatePMStock;
using Accounting.Application.Services.Store.ProductModelStock.Queries.GetAllProductModelStock;
using Accounting.Application.Services.Store.ProductModelStock.Queries.GetAllProductModelWithCategoryIdForInsertProductModelStock;
using Accounting.Application.Services.Store.ProductModelStock.Queries.GetBrandForInsertProductModelStock;
using Accounting.Application.Services.Store.ProductModelStock.Queries.GetCategoryForInsertProductModelStock;
using Accounting.Application.Services.Store.ProductModelStock.Queries.GetProductModelMediaWithIdForPMS;
using Accounting.Application.Services.Store.ProductModelStock.Queries.GetStorehouseForInsertProductModelStock;
using Accounting.Application.Services.Store.ProductModelStock.Queries.GetUnitForInsertProductModelStock;
using Accounting.Application.Services.Store.ProductModelStock.Queries.StoreGetAllUnitsForInsertProductModelStockGift;
using Accounting.Application.Services.Store.ProductModelStock.Queries.StoreGetProductModelStockWithId;
using Accounting.Application.Services.Store.ProductModelStock.Queries.StoreGetUnitForInsertProductModelStockOff;
using Accounting.Application.Services.Store.ProductModelStock.Queries.StoreGetValueTypeForProductModelStockOff;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Store.ProductModelStock;

public class ProductModelStockFacad(IDataBaseContext context, IDateTimeService dateTimeService, IHttpContextAccessor httpContextAccessor) : IProductModelStockFacad
{
    private readonly IDataBaseContext _context = context;
    private readonly IDateTimeService _dateTimeService = dateTimeService;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    private IStoreInsertProductModelStockService _storeInsertProductModelStockService;
    public IStoreInsertProductModelStockService storeInsertProductModelStockService
    {
        get
        {
            return _storeInsertProductModelStockService = _storeInsertProductModelStockService ?? new StoreInsertProductModelStockService(_context, _httpContextAccessor, _dateTimeService);
        }
    }
    private IGetAllProductModelWithCategoryIdForInsertProductModelStockService _getAllProductModelWithCategoryIdForInsertProductModelStockService;
    public IGetAllProductModelWithCategoryIdForInsertProductModelStockService getAllProductModelWithCategoryIdForInsertProductModelStockService
    {
        get
        {
            return _getAllProductModelWithCategoryIdForInsertProductModelStockService = _getAllProductModelWithCategoryIdForInsertProductModelStockService ?? new GetAllProductModelWithCategoryIdForInsertProductModelStockService(_context);
        }
    }
    private IGetBrandForInsertProductModelStockService _getBrandForInsertProductModelStockService;
    public IGetBrandForInsertProductModelStockService getBrandForInsertProductModelStockService
    {
        get
        {
            return _getBrandForInsertProductModelStockService = _getBrandForInsertProductModelStockService ?? new GetBrandForInsertProductModelStockService(_context);
        }
    }

    private IStoreGetCategoryForInsertProductModelStockService _storeGetCategoryForInsertProductModelStockService;
    public IStoreGetCategoryForInsertProductModelStockService storeGetCategoryForInsertProductModelStockService
    {
        get
        {
            return _storeGetCategoryForInsertProductModelStockService = _storeGetCategoryForInsertProductModelStockService ?? new StoreGetCategoryForInsertProductModelStockService(_context);
        }
    }
    private IStoreGetStorehouseForInsertProductModelStockService _storeGetStorehouseForInsertProductModelStockService;
    public IStoreGetStorehouseForInsertProductModelStockService storeGetStorehouseForInsertProductModelStockService
    {
        get
        {
            return _storeGetStorehouseForInsertProductModelStockService = _storeGetStorehouseForInsertProductModelStockService ?? new StoreGetStorehouseForInsertProductModelStockService(_context);
        }
    }
    private IGetUnitForInsertProductModelStockService _getUnitForInsertProductModelStockService;
    public IGetUnitForInsertProductModelStockService getUnitForInsertProductModelStockService
    {
        get
        {
            return _getUnitForInsertProductModelStockService = _getUnitForInsertProductModelStockService ?? new GetUnitForInsertProductModelStockService(_context);
        }
    }
    private IGetAllProductModelStockService _getAllProductModelStockService;
    public IGetAllProductModelStockService getAllProductModelStockService
    {
        get
        {
            return _getAllProductModelStockService = _getAllProductModelStockService ?? new GetAllProductModelStockService(_context);
        }
    }

    private IGetProductModelMediaWithIdForPMSService _getProductModelMediaWithIdForPMSService;
    public IGetProductModelMediaWithIdForPMSService getProductModelMediaWithIdForPMSService
    {
        get
        {
            return _getProductModelMediaWithIdForPMSService = _getProductModelMediaWithIdForPMSService ?? new GetProductModelMediaWithIdForPMSService(_context);
        }
    }

    private IStoreGetAllUnitsForInsertProductModelStockGiftService _storeGetAllUnitsForInsertProductModelStockGiftService;
    public IStoreGetAllUnitsForInsertProductModelStockGiftService storeGetAllUnitsForInsertProductModelStockGiftService
    {
        get
        {
            return _storeGetAllUnitsForInsertProductModelStockGiftService = _storeGetAllUnitsForInsertProductModelStockGiftService ?? new StoreGetAllUnitsForInsertProductModelStockGiftService(_context);
        }
    }

    private IStoreInsertProductModelOffForPMStockService _storeInsertProductModelOffForPMStockService;
    public IStoreInsertProductModelOffForPMStockService storeInsertProductModelOffForPMStockService
    {
        get
        {
            return _storeInsertProductModelOffForPMStockService = _storeInsertProductModelOffForPMStockService ?? new StoreInsertProductModelOffForPMStockService(_context);
        }
    }
    private IStoreUpdateProductModelStockService _storeUpdateProductModelStockService;
    public IStoreUpdateProductModelStockService storeUpdateProductModelStockService
    {
        get
        {
            return _storeUpdateProductModelStockService = _storeUpdateProductModelStockService ?? new StoreUpdateProductModelStockService(_context);
        }
    }
    private IStoreGetProductModelStockWithIdService _storeGetProductModelStockWithIdService;
    public IStoreGetProductModelStockWithIdService storeGetProductModelStockWithIdService
    {
        get
        {
            return _storeGetProductModelStockWithIdService = _storeGetProductModelStockWithIdService ?? new StoreGetProductModelStockWithIdService(_context);
        }
    }
    private IGetAllProductModelPropertySubPropertyForUpdatePMStockService _getAllProductModelPropertySubPropertyForUpdatePMStockService;
    public IGetAllProductModelPropertySubPropertyForUpdatePMStockService getAllProductModelPropertySubPropertyForUpdatePMStockService
    {
        get
        {
            return _getAllProductModelPropertySubPropertyForUpdatePMStockService = _getAllProductModelPropertySubPropertyForUpdatePMStockService ?? new GetAllProductModelPropertySubPropertyForUpdatePMStockService(_context);
        }
    }

    private IStoreGetUnitForInsertProductModelStockOffService _getUnitForInsertProductModelStockOffService;
    public IStoreGetUnitForInsertProductModelStockOffService getUnitForInsertProductModelStockOffService
    {
        get
        {
            return _getUnitForInsertProductModelStockOffService = _getUnitForInsertProductModelStockOffService ?? new StoreGetUnitForInsertProductModelStockOffService(_context);
        }
    }

    private IStoreGetValueTypeForProductModelStockOffService _storeGetValueTypeForProductModelStockOffService;
    public IStoreGetValueTypeForProductModelStockOffService storeGetValueTypeForProductModelStockOffService
    {
        get
        {
            return _storeGetValueTypeForProductModelStockOffService = _storeGetValueTypeForProductModelStockOffService ?? new StoreGetValueTypeForProductModelStockOffService(_context);
        }
    }
    private IDeleteProductModelStockOffInDateService _deleteProductModelStockOffInDateService;
    public IDeleteProductModelStockOffInDateService deleteProductModelStockOffInDateService
    {
        get
        {
            return _deleteProductModelStockOffInDateService = _deleteProductModelStockOffInDateService ?? new DeleteProductModelStockOffInDateService(_context);
        }
    }

    private IDeleteProductModelStockOffInDateDetailsOffService _deleteProductModelStockOffInDateDetailsOffService;
    public IDeleteProductModelStockOffInDateDetailsOffService deleteProductModelStockOffInDateDetailsOffService
    {
        get
        {
            return _deleteProductModelStockOffInDateDetailsOffService = _deleteProductModelStockOffInDateDetailsOffService ?? new DeleteProductModelStockOffInDateDetailsOffService(_context);
        }
    }

    private IDeleteProductModelStockOffInDateDetailsGiftService _deleteProductModelStockOffInDateDetailsGiftService;
    public IDeleteProductModelStockOffInDateDetailsGiftService deleteProductModelStockOffInDateDetailsGiftService
    {
        get
        {
            return _deleteProductModelStockOffInDateDetailsGiftService = _deleteProductModelStockOffInDateDetailsGiftService ?? new DeleteProductModelStockOffInDateDetailsGiftService(_context);
        }
    }
}