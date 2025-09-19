using Accounting.Application.Services.Store.Brand.Queries.GetAllBrandForStore;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.Brand.Queries;

public interface IGetAllBrandForStoreService
{
    ResultDto<List<ResultGetAllBrandForStoreDto>> GetAllBrandForStore();
}