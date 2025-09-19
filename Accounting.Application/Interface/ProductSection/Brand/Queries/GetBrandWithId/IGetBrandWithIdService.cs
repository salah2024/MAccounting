using Accounting.Application.Services.ProductSection.Brand.Queries.GetBrandWithId;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.ProductSection.Brand.Queries.GetBrandWithId;

public interface IGetBrandWithIdService
{
    ResultDto<ResultGetBrandWithIdDto> GetBrandWithId(RequestBrandWithIdDto Request, ResultGetTokenDto resultGetTokenDto);
}