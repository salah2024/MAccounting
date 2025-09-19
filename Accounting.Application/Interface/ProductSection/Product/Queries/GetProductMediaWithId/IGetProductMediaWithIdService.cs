using Accounting.Application.Services.ProductSection.Product.Queries.GetProductMediaWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Product.Queries.GetProductMediaWithId;

public interface IGetProductMediaWithIdService
{
    ResultDto<ResultProductMediaWithIdDto> GetProductMediaWithId(RequestProductMediaWithIdDto Request);
}