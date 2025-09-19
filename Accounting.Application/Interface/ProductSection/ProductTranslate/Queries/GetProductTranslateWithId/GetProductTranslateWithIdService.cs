using Accounting.Application.Services.ProductSection.ProductTranslate.Queries.GetProductTranslateWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.ProductTranslate.Queries.GetProductTranslateWithId;

public interface IGetProductTranslateWithIdService
{
    ResultDto<ResultGetProductTranslateWithIdDto> GetProductTranslateWithId(RequestGetProductTranslateWithIdDto Request);
}