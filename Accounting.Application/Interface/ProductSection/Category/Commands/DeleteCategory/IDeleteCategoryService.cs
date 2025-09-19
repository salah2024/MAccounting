using Accounting.Application.Services.ProductSection.Category.Commands.DeleteCategory;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Category.Commands.DeleteCategory;

public interface IDeleteCategoryService
{
    ResultDto DeleteCategory(RequestDeleteCategoryDto request);
}