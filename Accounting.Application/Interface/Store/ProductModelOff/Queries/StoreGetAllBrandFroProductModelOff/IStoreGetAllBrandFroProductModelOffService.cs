using Accounting.Application.Services.Store.ProductModelOff.Queries.StoreGetAllBrandFroProductModelOff;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.ProductModelOff.Queries.StoreGetAllBrandFroProductModelOff;

public interface IStoreGetAllBrandFroProductModelOffService
{
    ResultDto<List<ResultBrandsForProductModelOffDto>> StoreGetAllBrandFroProductModelOff();
}