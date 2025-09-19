using Accounting.Application.Services.ProductSection.Brand.Queries.GetBrandMediaWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Brand.Queries.GetBrandMediaWithId;

public interface IGetBrandMediaWithIdService
{
    ResultDto<ResultBrandMediaWithIdDto> GetBrandMediaWithId(RequestBrandMediaWithIdDto Request);
}