using Accounting.Application.Services.Store.Search.Queries.StoreGetAllProductModelsWithName;

namespace Accounting.Application.Services.Store.Search.Queries.StoreGetAllCategoriesWithName;

public class ResultStoreGetAllDataWithNameDto
{
    public List<ResultStoreGetAllCategoriesWithNameDto> lstCategories { get; set; }
    public List<ResultStoreGetAllProductModelsWithNameDto> lstProducts { get; set; }
}