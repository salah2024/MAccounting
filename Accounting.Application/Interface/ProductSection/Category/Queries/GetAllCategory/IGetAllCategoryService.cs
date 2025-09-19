using Accounting.Application.Services.ProductSection.Category.Queries.GetAllCategory;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Category.Queries.GetAllCategory;

public interface IGetAllCategoryService
{
    ResultDto<List<ResultGetAllCategoryDto>> GetAllCategory(RequestGetAllCategoryDto Request);
}