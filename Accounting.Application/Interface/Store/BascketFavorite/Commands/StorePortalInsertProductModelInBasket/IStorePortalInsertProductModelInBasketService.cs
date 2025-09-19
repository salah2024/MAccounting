using Accounting.Application.Services.Store.BascketFavorite.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.BascketFavorite.Commands.StorePortalInsertProductModelInBasket;

public interface IStorePortalInsertProductModelInBasketService
{
    ResultDto InsertProductModelInBasket(InsertProductModelInBasketFrm request);
}
