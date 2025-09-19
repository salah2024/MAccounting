using Accounting.Application.Services.Store.Search.Queries.StoreGetAllCategoriesWithName;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.Search.StoreGetAllCategoriesWithName;

public interface IStoreGetAllCategoriesWithNameService
{
    ResultDto<List<ResultStoreGetAllCategoriesWithNameDto>>
        StoreGetAllCategoriesWithName(RequestStoreGetAllCategoriesOrProductsWithNameDto Request);
}