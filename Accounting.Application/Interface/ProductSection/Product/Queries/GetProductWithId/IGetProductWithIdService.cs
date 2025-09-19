using Accounting.Application.Services.ProductSection.Product.Queries.GetProductWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Product.Queries.GetProductWithId;

public interface IGetProductWithIdService
{
    ResultDto<ResultGetProductWithIdDto> GetProductWithId(RequestGetProductWithIdDto request);
}