using Accounting.Application.Services.ProductSection.Category.Queries.GetCategoryMediaWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Category.Queries.GetCategoryMediaWithId;

public interface IGetCategoryMediaWithIdService
{
    ResultDto<ResultCategoryMediaWithIdDto> GetCategoryMediaWithId(RequestCategoryMediaWithIdDto Request);
}