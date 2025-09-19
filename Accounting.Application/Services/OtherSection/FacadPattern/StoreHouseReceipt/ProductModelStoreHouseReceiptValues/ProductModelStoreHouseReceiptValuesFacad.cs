using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.ProductModelStoreHouseReceipt.ProductModelStoreHouseReceiptValues;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Commands.InsertNewProductModelStoreHouseReceiptValues;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Commands.UpdateProductModelStoreHouseReceiptValues;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Queries.GetAllCountRelateUnitBaseForPMSHRV;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Queries.GetAllProductModelStoreHouseReceiptValues;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Queries.GetStorehouseForPMSHReceiptValues;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Queries.GetProductModelStoreHouseReceiptValuesWithId;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Queries.GetUnitsForPMSHReceiptValues;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Commands.InsertNewProductModelStoreHouseReceiptValues;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Commands.UpdateProductModelStoreHouseReceiptValues;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Queries.GetAllCountRelateUnitBaseForPMSHRV;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Queries.GetAllProductModelStoreHouseReceiptValues;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Queries.GetProductModelStoreHouseReceiptValuesWithId;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Queries.GetUnitsForPMSHReceiptValues;
using DbLogger.Core.Application;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Queries.GetStorehouseForPMSHReceiptValues;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Commands.DeleteProductModelStoreHouseReceiptValues;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Commands.DeleteProductModelStoreHouseReceiptValues;
using Microsoft.AspNetCore.Http;
using Accounting.Application.Interface.DateTimeSection;

namespace Accounting.Application.Services.OtherSection.FacadPattern.ProductModelStoreHouseReceipt.ProductModelStoreHouseReceiptValues;



public class ProductModelStoreHouseReceiptValuesFacad : IProductModelStoreHouseReceiptValuesFacad
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IDateTimeService _dateTimeService;
    public ProductModelStoreHouseReceiptValuesFacad(IDataBaseContext context, IAppLogService appLogService, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService)
    {
        _context = context;
        _appLogService = appLogService;
        _httpContextAccessor = httpContextAccessor;
        _dateTimeService = dateTimeService;
    }
    private IGetStorehouseForPMSHReceiptValuesService _getStorehouseForPMSHReceiptValuesService;
    public IGetStorehouseForPMSHReceiptValuesService getStorehouseForPMSHReceiptValuesService
    {
        get
        {
            return _getStorehouseForPMSHReceiptValuesService = _getStorehouseForPMSHReceiptValuesService ?? new GetStorehouseForPMSHReceiptValuesService(_context, _appLogService);
        }
    }

    private IUpdateProductModelStoreHouseReceiptValuesService _updateProductModelStoreHouseReceiptValuesService;
    public IUpdateProductModelStoreHouseReceiptValuesService updateProductModelStoreHouseReceiptValuesService
    {
        get
        {
            return _updateProductModelStoreHouseReceiptValuesService = _updateProductModelStoreHouseReceiptValuesService ?? new UpdateProductModelStoreHouseReceiptValuesService(_context, _httpContextAccessor, _dateTimeService);
        }
    }
    private IDeleteProductModelStoreHouseReceiptValuesService _deleteProductModelStoreHouseReceiptValuesService;
    public IDeleteProductModelStoreHouseReceiptValuesService deleteProductModelStoreHouseReceiptValuesService
    {
        get
        {
            return _deleteProductModelStoreHouseReceiptValuesService = _deleteProductModelStoreHouseReceiptValuesService ?? new DeleteProductModelStoreHouseReceiptValuesService(_context, _appLogService);
        }
    }

    private IGetProductModelStoreHouseReceiptValuesWithIdService _getProductModelStoreHouseReceiptValuesWithIdService;
    public IGetProductModelStoreHouseReceiptValuesWithIdService getProductModelStoreHouseReceiptValuesWithIdService
    {
        get
        {
            return _getProductModelStoreHouseReceiptValuesWithIdService = _getProductModelStoreHouseReceiptValuesWithIdService ?? new GetProductModelStoreHouseReceiptValuesWithIdService(_context, _appLogService);
        }
    }

    private IInsertNewProductModelStoreHouseReceiptValuesService _insertNewProductModelStoreHouseReceiptValuesService;
    public IInsertNewProductModelStoreHouseReceiptValuesService insertNewProductModelStoreHouseReceiptValuesService
    {
        get
        {
            return _insertNewProductModelStoreHouseReceiptValuesService = _insertNewProductModelStoreHouseReceiptValuesService ?? new InsertNewProductModelStoreHouseReceiptValuesService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IGetUnitsForPMSHReceiptValuesService _getUnitsForPMSHReceiptValuesService;
    public IGetUnitsForPMSHReceiptValuesService getUnitsForPMSHReceiptValuesService
    {
        get
        {
            return _getUnitsForPMSHReceiptValuesService = _getUnitsForPMSHReceiptValuesService ?? new GetUnitsForPMSHReceiptValuesService(_context, _appLogService);
        }
    }
    private IGetAllProductModelStoreHouseReceiptValuesService _getAllProductModelStoreHouseReceiptValuesService;
    public IGetAllProductModelStoreHouseReceiptValuesService getAllProductModelStoreHouseReceiptValuesService
    {
        get
        {
            return _getAllProductModelStoreHouseReceiptValuesService = _getAllProductModelStoreHouseReceiptValuesService ?? new GetAllProductModelStoreHouseReceiptValuesService(_context, _appLogService);
        }
    }
    private IGetAllCountRelateUnitBaseForPMSHRVService _getAllCountRelateUnitBaseForPMSHRVService;
    public IGetAllCountRelateUnitBaseForPMSHRVService getAllCountRelateUnitBaseForPMSHRVService
    {
        get
        {
            return _getAllCountRelateUnitBaseForPMSHRVService = _getAllCountRelateUnitBaseForPMSHRVService ?? new GetAllCountRelateUnitBaseForPMSHRVService(_context, _appLogService);
        }
    }

}