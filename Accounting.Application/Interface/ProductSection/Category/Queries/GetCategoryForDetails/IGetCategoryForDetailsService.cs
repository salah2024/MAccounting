using Accounting.Application.Services.ProductSection.Category.Queries.GetCategoryForDetails;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Category.Queries.GetCategoryForDetails;

public interface IGetCategoryForDetailsService
{
    public ResultDto<ResultCategoryForDetailsDto> GetCategoryForDetails(RequestCategoryForDetailsDto Request);
}