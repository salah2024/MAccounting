using Accounting.Application.Services.Store.Search.Queries.StoreGetAllCategoriesWithName;
using Accounting.Application.Services.Store.Search.Queries.StoreGetAllProductModelsWithName;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.Search.StoreGetAllProductModelsWithName;

public interface IStoreGetAllProductModelsWithNameService
{
    ResultDto<List<ResultStoreGetAllProductModelsWithNameDto>> StoreGetAllProductModelsWithName(RequestStoreGetAllCategoriesOrProductsWithNameDto Request);
}