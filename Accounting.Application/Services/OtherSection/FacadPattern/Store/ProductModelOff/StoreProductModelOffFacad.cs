using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Store.ProductModelOff;
using Accounting.Application.Interface.Store.ProductModel.Queries.GetValueTypeForProductModelOff;
using Accounting.Application.Interface.Store.ProductModelOff.Commands.StoreInsertProductModelOff;
using Accounting.Application.Interface.Store.ProductModelOff.Queries.StoreGetAllBrandFroProductModelOff;
using Accounting.Application.Interface.Store.ProductModelOff.Queries.StoreGetAllCategoriesForProducModelOff;
using Accounting.Application.Interface.Store.ProductModelOff.Queries.StoreGetAllProductModelForProductModelOff;
using Accounting.Application.Interface.Store.ProductModelOff.Queries.StoreGetAllUnitsForInsertProductModelOffGift;
using Accounting.Application.Interface.Store.ProductModelOff.Queries.StoreGetProductModelMediaWithIdForPMOff;
using Accounting.Application.Interface.Store.ProductModelOff.Queries.StoreGetUnitForProductModelOff;
using Accounting.Application.Services.Store.ProductModelOff.Commands.StoreInsertProductModelOff;
using Accounting.Application.Services.Store.ProductModelOff.Queries.GetValueTypeForProductModelOff;
using Accounting.Application.Services.Store.ProductModelOff.Queries.StoreGetAllBrandFroProductModelOff;
using Accounting.Application.Services.Store.ProductModelOff.Queries.StoreGetAllCategoriesForProducModelOff;
using Accounting.Application.Services.Store.ProductModelOff.Queries.StoreGetAllProductModelForProductModelOff;
using Accounting.Application.Services.Store.ProductModelOff.Queries.StoreGetAllUnitsForInsertProductModelOffGift;
using Accounting.Application.Services.Store.ProductModelOff.Queries.StoreGetProductModelMediaWithIdForPMOff;
using Accounting.Application.Services.Store.ProductModelOff.Queries.StoreGetUnitForProductModelOff;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Store.ProductModelOff;

public class StoreProductModelOffFacad : IStoreProductModelOffFacad
{
    private IDataBaseContext _context;
    public StoreProductModelOffFacad(IDataBaseContext context)
    {
        _context = context;
    }
    private IStoreGetAllCategoriesForProducModelOffService _storeGetAllCategoriesForProducModelOffService;
    public IStoreGetAllCategoriesForProducModelOffService storeGetAllCategoriesForProducModelOffService
    {
        get
        {
            return _storeGetAllCategoriesForProducModelOffService = _storeGetAllCategoriesForProducModelOffService ?? new StoreGetAllCategoriesForProducModelOffService(_context);
        }
    }
    private IStoreGetAllProductModelForProductModelOffService _storeGetAllProductModelForProductModelOffService;
    public IStoreGetAllProductModelForProductModelOffService storeGetAllProductModelForProductModelOffService
    {
        get
        {
            return _storeGetAllProductModelForProductModelOffService = _storeGetAllProductModelForProductModelOffService ?? new StoreGetAllProductModelForProductModelOffService(_context);
        }
    }
    private IStoreGetAllBrandFroProductModelOffService _storeGetAllBrandFroProductModelOffService;
    public IStoreGetAllBrandFroProductModelOffService storeGetAllBrandFroProductModelOffService
    {
        get
        {
            return _storeGetAllBrandFroProductModelOffService = _storeGetAllBrandFroProductModelOffService ?? new StoreGetAllBrandFroProductModelOffService(_context);
        }
    }
    private IStoreInsertProductModelOffService _storeInsertProductModelOffService;
    public IStoreInsertProductModelOffService storeInsertProductModelOffService
    {
        get
        {
            return _storeInsertProductModelOffService = _storeInsertProductModelOffService ?? new StoreInsertProductModelOffService(_context);
        }
    }

    private IGetValueTypeForProductModelOffService _getValueTypeForProductModelOffService;
    public IGetValueTypeForProductModelOffService getValueTypeForProductModelOffService
    {
        get
        {
            return _getValueTypeForProductModelOffService = _getValueTypeForProductModelOffService ?? new GetValueTypeForProductModelOffService(_context);
        }
    }
    private IStoreGetProductModelMediaWithIdForPMOffService _storeGetProductModelMediaWithIdForPMOffService;
    public IStoreGetProductModelMediaWithIdForPMOffService storeGetProductModelMediaWithIdForPMOffService
    {
        get
        {
            return _storeGetProductModelMediaWithIdForPMOffService = _storeGetProductModelMediaWithIdForPMOffService ?? new StoreGetProductModelMediaWithIdForPMOffService(_context);
        }
    }
    private IStoreGetAllUnitsForInsertProductModelOffGiftService _storeGetAllUnitsForInsertProductModelOffGiftService;
    public IStoreGetAllUnitsForInsertProductModelOffGiftService storeGetAllUnitsForInsertProductModelOffGiftService
    {
        get
        {
            return _storeGetAllUnitsForInsertProductModelOffGiftService = _storeGetAllUnitsForInsertProductModelOffGiftService ?? new StoreGetAllUnitsForInsertProductModelOffGiftService(_context);
        }
    }
    private IStoreGetUnitForInsertProductModelOffService _storeGetUnitForInsertProductModelOffService;
    public IStoreGetUnitForInsertProductModelOffService storeGetUnitForInsertProductModelOffService
    {
        get
        {
            return _storeGetUnitForInsertProductModelOffService = _storeGetUnitForInsertProductModelOffService ?? new StoreGetUnitForInsertProductModelOffService(_context);
        }
    }
}