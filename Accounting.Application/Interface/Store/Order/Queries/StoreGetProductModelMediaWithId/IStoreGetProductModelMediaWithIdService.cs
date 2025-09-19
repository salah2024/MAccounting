using Accounting.Application.Services.Store.Order.Queries.StoreGetProductModelMediaWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.Order.Queries.StoreGetProductModelMediaWithId;

public interface IStoreGetProductModelMediaWithIdService
{
    ResultDto<ResultStoreGetProductModelMediaWithIdDto> StoreGetProductModelMediaWithId(RequestStoreGetProductModelMediaWithIdDto Request);
}