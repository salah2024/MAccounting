using Accounting.Application.Interface.Store.Search.StoreGetAllCategoriesWithName;
using Accounting.Application.Interface.Store.Search.StoreGetAllProductModelsWithName;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Store.Search;

public interface IStoreSearchFacad
{
    IStoreGetAllCategoriesWithNameService storeGetAllCategoriesWithNameService { get; }
    IStoreGetAllProductModelsWithNameService storeGetAllProductModelsWithNameService { get; }
}