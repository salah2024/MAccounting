using Accounting.Application.Interface.Store.BascketFavorite.Queries.GetProductModelInBascketWithUserId;
using Accounting.Application.Interface.Store.ProductModel.Queries.GetAllProductModel;
using Accounting.Application.Interface.Store.ProductModel.Queries.GetProductModelWithAdditionalCode;
using Accounting.Application.Interface.Store.SellFactor.Commands.InsertNewSellFactorAndProductModels;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Store.StoreProductModel;

public interface IStoreProductModelFacad
{
    IStoreGetAllProductModelService storeGetAllProductModelService { get; }
    IStoreGetProductModelWithAdditionalCodeService storeGetProductModelWithAdditionalCodeService { get; }
    IStoreGetProductModelInBascketWithUserIdService storeGetProductModelInBascketWithUserIdService { get; }
    IInsertNewSellFactorAndProductModelsService insertNewSellFactorAndProductModelsService { get; }
}