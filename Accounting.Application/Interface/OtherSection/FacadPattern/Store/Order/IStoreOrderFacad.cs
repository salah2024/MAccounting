using Accounting.Application.Interface.Store.Order.Queries.StoreGetProductModelMediaWithId;
using Accounting.Application.Interface.Store.Order.Queries.StoreGetUserOrder;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Store.Order;

public interface IStoreOrderFacad
{
    IStoreGetUserOrderService storeGetUserOrderService { get; }
    IStoreGetProductModelMediaWithIdService storeGetProductModelMediaWithIdService { get; }
}