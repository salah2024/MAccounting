using Accounting.Application.Services.Store.ProductModel.Queries.GetAllProductModel;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.ProductModel.Queries.GetAllProductModel;

public interface IStoreGetAllProductModelService
{
    ResultDto<List<ProductModelForStoreDto>> StoreGetAllProductModel(RequestStoreGetAllProductModelDto Request);
}