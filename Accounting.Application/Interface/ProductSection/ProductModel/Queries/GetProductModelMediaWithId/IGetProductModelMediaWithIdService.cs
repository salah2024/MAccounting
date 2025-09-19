using Accounting.Application.Services.ProductSection.ProductModel.Queries.GetProductModelMediaWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.ProductModel.Queries.GetProductModelMediaWithId;

public interface IGetProductModelMediaWithIdService
{
    ResultDto<ResultProductModelMediaWithIdDto> GetProductModelMediaWithId(RequestProductModelMediaWithIdDto Request);
}