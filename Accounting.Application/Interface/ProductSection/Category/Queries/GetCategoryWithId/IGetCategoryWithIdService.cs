using Accounting.Application.Services.ProductSection.Category.Queries.GetCategoryWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Category.Queries.GetCategoryWithId;

public interface IGetCategoryWithIdService
{
    ResultDto<ResultGetCategoryWithIdDto> GetCategoryWithId(RequestCategoryWithIdDto Request);
}