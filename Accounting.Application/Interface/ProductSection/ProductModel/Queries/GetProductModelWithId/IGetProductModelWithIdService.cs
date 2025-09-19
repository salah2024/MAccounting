using Accounting.Application.Services.ProductSection.ProductModel.Queries.GetProductModelWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.ProductModel.Queries.GetProductModelWithId;

public interface IGetProductModelWithIdService
{
    ResultDto<ResultGetProductModelWithIdDto> GetProductModelWithId(RequestGetProductModelWithIdDto request);
}