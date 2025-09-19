using Accounting.Application.Services.ProductSection.ProductModel.Queries.GetAllProductModel;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.ProductModel.Queries.GetAllProductModel;

public interface IGetAllProductModelService
{
    ResultDto<List<ResultGetAllProductModelDto>> GetAllProductModelList(RequestGetAllProductModelDto Request);
}