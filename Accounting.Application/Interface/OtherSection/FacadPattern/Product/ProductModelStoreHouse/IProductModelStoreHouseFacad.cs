using Accounting.Application.Interface.ProductSection.ProductModelStoreHouse.Commands.DeleteMaxMinOrderPointForSH;
using Accounting.Application.Interface.ProductSection.ProductModelStoreHouse.Commands.DeleteProductModelStoreHouse;
using Accounting.Application.Interface.ProductSection.ProductModelStoreHouse.Commands.InsertMaxMinOrderPointForSH;
using Accounting.Application.Interface.ProductSection.ProductModelStoreHouse.Commands.InsertNewProductModelStoreHouse;
using Accounting.Application.Interface.ProductSection.ProductModelStoreHouse.Commands.UpdateProductModelStorehouse;
using Accounting.Application.Interface.ProductSection.ProductModelStoreHouse.Queries.GetAllProductModelStoreHouse;
using Accounting.Application.Interface.ProductSection.ProductModelStoreHouse.Queries.GetAllStorehouseForProductModelStorehouse;
using Accounting.Application.Interface.ProductSection.ProductModelStoreHouse.Queries.GetMaxMinOrderPointForSHWithPMSHId;
using Accounting.Application.Interface.ProductSection.ProductModelStoreHouse.Queries.GetProductModelStoreHouseWithId;
using Accounting.Application.Interface.ProductSection.ProductModelStoreHouse.Queries.GetUnitsForPMSH;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Product.ProductModelStoreHouse;

public interface IProductModelStoreHouseFacad
{
    IInsertNewProductModelStoreHouseService insertNewProductModelStoreHouseService { get; }
    IUpdateProductModelStorehouseService updateProductModelStorehouseService { get; }
    IDeleteProductModelStoreHouseService deleteProductModelStoreHouseService { get; }
    IGetAllProductModelStoreHouseService getAllProductModelStoreHouseService { get; }
    IGetAllStorehouseForProductModelStorehouseService getAllStorehouseForProductModelStorehouseService { get; }
    IGetProductModelStoreHouseWithIdService getProductModelStoreHouseWithIdService { get; }
    IInsertMaxMinOrderPointForSHService insertMaxMinOrderPointForSHService { get; }
    IGetUnitsForPMSHService getUnitsForPMSHService { get; }
    IGetMaxMinOrderPointForSHWithPMSHIdService getMaxMinOrderPointForSHWithPMSHIdService { get; }
    IDeleteMaxMinOrderPointForSHService deleteMaxMinOrderPointForSHService { get; }
}