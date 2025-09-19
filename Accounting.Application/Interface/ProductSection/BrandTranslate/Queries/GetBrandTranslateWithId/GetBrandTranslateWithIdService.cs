using Accounting.Application.Services.ProductSection.BrandTranslate.Queries.GetBrandTranslateWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.BrandTranslate.Queries.GetBrandTranslateWithId;

public interface IGetBrandTranslateWithIdService
{
    ResultDto<ResultGetBrandTranslateWithIdDto> GetBrandTranslateWithId(RequestGetBrandTranslateWithIdDto Request);
}