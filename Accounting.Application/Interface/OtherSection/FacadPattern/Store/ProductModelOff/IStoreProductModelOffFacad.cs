using Accounting.Application.Interface.Store.ProductModel.Queries.GetValueTypeForProductModelOff;
using Accounting.Application.Interface.Store.ProductModelOff.Commands.StoreInsertProductModelOff;
using Accounting.Application.Interface.Store.ProductModelOff.Queries.StoreGetAllBrandFroProductModelOff;
using Accounting.Application.Interface.Store.ProductModelOff.Queries.StoreGetAllCategoriesForProducModelOff;
using Accounting.Application.Interface.Store.ProductModelOff.Queries.StoreGetAllProductModelForProductModelOff;
using Accounting.Application.Interface.Store.ProductModelOff.Queries.StoreGetAllUnitsForInsertProductModelOffGift;
using Accounting.Application.Interface.Store.ProductModelOff.Queries.StoreGetProductModelMediaWithIdForPMOff;
using Accounting.Application.Interface.Store.ProductModelOff.Queries.StoreGetUnitForProductModelOff;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Store.ProductModelOff;

public interface IStoreProductModelOffFacad
{
    IStoreGetAllCategoriesForProducModelOffService storeGetAllCategoriesForProducModelOffService { get; }
    IStoreGetAllProductModelForProductModelOffService storeGetAllProductModelForProductModelOffService { get; }
    IStoreGetAllBrandFroProductModelOffService storeGetAllBrandFroProductModelOffService { get; }
    IStoreInsertProductModelOffService storeInsertProductModelOffService { get; }
    IGetValueTypeForProductModelOffService getValueTypeForProductModelOffService { get; }
    IStoreGetProductModelMediaWithIdForPMOffService storeGetProductModelMediaWithIdForPMOffService { get; }
    IStoreGetAllUnitsForInsertProductModelOffGiftService storeGetAllUnitsForInsertProductModelOffGiftService { get; }
    IStoreGetUnitForInsertProductModelOffService storeGetUnitForInsertProductModelOffService { get; }
}