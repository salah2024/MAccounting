using Accounting.Application.Services.Store.ProductModelOff.Queries.StoreGetAllCategoriesForProducModelOff;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.ProductModelOff.Queries.StoreGetAllCategoriesForProducModelOff;

public interface IStoreGetAllCategoriesForProducModelOffService
{
    ResultDto<List<ResultStoreGetAllCategoriesForProducModelOffDto>> GetCategoryForComboInProduct(string LangId);
}