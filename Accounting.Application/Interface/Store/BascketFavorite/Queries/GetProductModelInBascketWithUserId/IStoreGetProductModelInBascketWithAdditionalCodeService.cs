using Accounting.Application.Services.Store.BascketFavorite.Queries.GetProductModelInBascketWithUserId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.BascketFavorite.Queries.GetProductModelInBascketWithUserId;

public interface IStoreGetProductModelInBascketWithUserIdService
{
    ResultDto<UserBasketForStoreWithUserIdDto>
        StoreGetProductModelInBascketWithUserId(StoreGetProductModelInBascketWithUserIdDto Request);
}