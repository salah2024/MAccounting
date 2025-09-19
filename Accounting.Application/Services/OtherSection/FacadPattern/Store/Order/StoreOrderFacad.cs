using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Store.Order;
using Accounting.Application.Interface.Store.Order.Queries.StoreGetProductModelMediaWithId;
using Accounting.Application.Interface.Store.Order.Queries.StoreGetUserOrder;
using Accounting.Application.Services.Store.Order.Queries.StoreGetProductModelMediaWithId;
using Accounting.Application.Services.Store.Order.Queries.StoreGetUserOrder;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Store.Order;

public class StoreOrderFacad: IStoreOrderFacad
{
    private IDataBaseContext _context;
    public StoreOrderFacad(IDataBaseContext context)
    {
        _context = context;
    }
    private IStoreGetUserOrderService _storeGetUserOrderService;
    public IStoreGetUserOrderService storeGetUserOrderService
    {
        get
        {
            return _storeGetUserOrderService = _storeGetUserOrderService ?? new StoreGetUserOrderService(_context);
        }
    }
    private IStoreGetProductModelMediaWithIdService _storeGetProductModelMediaWithIdService;
    public IStoreGetProductModelMediaWithIdService storeGetProductModelMediaWithIdService
    {
        get
        {
            return _storeGetProductModelMediaWithIdService = _storeGetProductModelMediaWithIdService ?? new StoreGetProductModelMediaWithIdService(_context);
        }
    }
}