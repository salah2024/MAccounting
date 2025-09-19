using Accounting.Application.Services.Store.Order.Queries.StoreGetUserOrder;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.Order.Queries.StoreGetUserOrder;

public interface IStoreGetUserOrderService
{
    ResultDto<List<ResultGetUserOrderDetailsDto>> StoreGetUserOrder(RequestGetUserOrderDetailsDto Request);
}