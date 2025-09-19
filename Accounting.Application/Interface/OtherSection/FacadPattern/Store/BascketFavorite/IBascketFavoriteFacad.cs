using Accounting.Application.Interface.Store.BascketFavorite.Commands.DeleteProductModelFromBasket;
using Accounting.Application.Interface.Store.BascketFavorite.Commands.InsertNewUserBascketFavorite;
using Accounting.Application.Interface.Store.BascketFavorite.Commands.StorePortalInsertProductModelInBasket;
using Accounting.Application.Interface.Store.BascketFavorite.Commands.UpdateProductModelCountInBasket;
using Accounting.Application.Interface.Store.BascketFavorite.Queries.GetProductModelInBascketWithUserId;
using Accounting.Application.Interface.Store.StorePortal.Commands.DeleteBasketFavorite;
using Accounting.Application.Interface.Store.StorePortal.Queries.GetBascketCountWithUserId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Store.BascketFavorite;

public interface IBascketFavoriteFacad
{
    IInsertNewUserBascketService insertNewUserBascketService { get; }
    IStoreGetProductModelInBascketWithUserIdService storeGetProductModelInBascketWithUserIdService { get; }
    IStorePortalGetProductModelInBascketWithUserIdService storePortalGetProductModelInBascketWithUserIdService { get; }
    IGetBascketCountWithUserIdService getBascketCountWithUserIdService { get; }
    IDeleteProductModelFromBasketService deleteProductModelFromBasketService { get; }
    IDeleteBasketFavoriteService deleteBasketFavoriteService { get; }
    IUpdateProductModelCountInBasketService updateProductModelCountInBasketService { get; }
    IStorePortalInsertProductModelInBasketService storePortalInsertProductModelInBasketService { get; }
}