using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Product.ProductModelStoreHouse;
using Accounting.Application.Interface.ProductSection.ProductModelStoreHouse.Commands.DeleteMaxMinOrderPointForSH;
using Accounting.Application.Interface.ProductSection.ProductModelStoreHouse.Commands.DeleteProductModelStoreHouse;
using Accounting.Application.Interface.ProductSection.ProductModelStoreHouse.Commands.InsertMaxMinOrderPointForSH;
using Accounting.Application.Interface.ProductSection.ProductModelStoreHouse.Commands.InsertNewProductModelStoreHouse;
using Accounting.Application.Interface.ProductSection.ProductModelStoreHouse.Commands.UpdateProductModelStorehouse;
using Accounting.Application.Interface.ProductSection.ProductModelStoreHouse.Queries.GetAllProductModelStoreHouse;
using Accounting.Application.Interface.ProductSection.ProductModelStoreHouse.Queries.GetAllStorehouseForProductModelStorehouse;
using Accounting.Application.Interface.ProductSection.ProductModelStoreHouse.Queries.GetMaxMinOrderPointForSHWithPMSHId;
using Accounting.Application.Interface.ProductSection.ProductModelStoreHouse.Queries.GetProductModelStoreHouseWithId;
using Accounting.Application.Interface.ProductSection.ProductModelStoreHouse.Queries.GetUnitsForPMSH;
using Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Commands.DeleteMaxMinOrderPointForSH;
using Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Commands.DeleteProductModelStoreHouse;
using Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Commands.InsertMaxMinOrderPointForSH;
using Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Commands.InsertNewProductModelStoreHouse;
using Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Commands.UpdateProductModelStorehouse;
using Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Queries.GetAllProductModelStoreHouse;
using Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Queries.GetAllStorehouseForProductModelStorehouse;
using Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Queries.GetMaxMinOrderPointForSHWithPMSHId;
using Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Queries.GetProductModelStoreHouseWithId;
using Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Queries.GetUnitsForPMSH;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Product.ProductModelStoreHouse;

public class ProductModelStoreHouseFacad: IProductModelStoreHouseFacad
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public ProductModelStoreHouseFacad(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    private IInsertNewProductModelStoreHouseService _insertNewProductModelStoreHouseService;
    public IInsertNewProductModelStoreHouseService insertNewProductModelStoreHouseService
    {
        get
        {
            return _insertNewProductModelStoreHouseService = _insertNewProductModelStoreHouseService ?? new InsertNewProductModelStoreHouseService(_context, _appLogService);
        }
    }

    private IUpdateProductModelStorehouseService _updateProductModelStorehouseService;
    public IUpdateProductModelStorehouseService updateProductModelStorehouseService
    {
        get
        {
            return _updateProductModelStorehouseService = _updateProductModelStorehouseService ?? new UpdateProductModelStorehouseService(_context, _appLogService);
        }
    }

    private IDeleteProductModelStoreHouseService _deleteProductModelStoreHouseService;
    public IDeleteProductModelStoreHouseService deleteProductModelStoreHouseService
    {
        get
        {
            return _deleteProductModelStoreHouseService = _deleteProductModelStoreHouseService ?? new DeleteProductModelStoreHouseService(_context, _appLogService);
        }
    }

    private IGetAllProductModelStoreHouseService _getAllProductModelStoreHouseService;
    public IGetAllProductModelStoreHouseService getAllProductModelStoreHouseService
    {
        get
        {
            return _getAllProductModelStoreHouseService = _getAllProductModelStoreHouseService ?? new GetAllProductModelStoreHouseService(_context, _appLogService);
        }
    }

    private IGetAllStorehouseForProductModelStorehouseService _getAllStorehouseForProductModelStorehouseService;
    public IGetAllStorehouseForProductModelStorehouseService getAllStorehouseForProductModelStorehouseService
    {
        get
        {
            return _getAllStorehouseForProductModelStorehouseService = _getAllStorehouseForProductModelStorehouseService ?? new GetAllStorehouseForProductModelStorehouseService(_context, _appLogService);
        }
    }

    private IGetProductModelStoreHouseWithIdService _getProductModelStoreHouseWithIdService;
    public IGetProductModelStoreHouseWithIdService getProductModelStoreHouseWithIdService
    {
        get
        {
            return _getProductModelStoreHouseWithIdService = _getProductModelStoreHouseWithIdService ?? new GetProductModelStoreHouseWithIdService(_context, _appLogService);
        }
    }

    private IInsertMaxMinOrderPointForSHService _insertMaxMinOrderPointForSHService;
    public IInsertMaxMinOrderPointForSHService insertMaxMinOrderPointForSHService
    {
        get
        {
            return _insertMaxMinOrderPointForSHService = _insertMaxMinOrderPointForSHService ?? new InsertMaxMinOrderPointForSHService(_context);
        }
    }

    private IGetUnitsForPMSHService _getUnitsForPMSHService;
    public IGetUnitsForPMSHService getUnitsForPMSHService
    {
        get
        {
            return _getUnitsForPMSHService = _getUnitsForPMSHService ?? new GetUnitsForPMSHService(_context);
        }
    }
    private IGetMaxMinOrderPointForSHWithPMSHIdService _getMaxMinOrderPointForSHWithPMSHIdService;
    public IGetMaxMinOrderPointForSHWithPMSHIdService getMaxMinOrderPointForSHWithPMSHIdService
    {
        get
        {
            return _getMaxMinOrderPointForSHWithPMSHIdService = _getMaxMinOrderPointForSHWithPMSHIdService ?? new GetMaxMinOrderPointForSHWithPMSHIdService(_context);
        }
    }

    private IDeleteMaxMinOrderPointForSHService _deleteMaxMinOrderPointForSHService;
    public IDeleteMaxMinOrderPointForSHService deleteMaxMinOrderPointForSHService
    {
        get
        {
            return _deleteMaxMinOrderPointForSHService = _deleteMaxMinOrderPointForSHService ?? new DeleteMaxMinOrderPointForSHService(_context);
        }
    }
}