using Accounting.Application.Services.ProductSection.Category.Commands.InsertNewCategory;
using Accounting.Application.Services.ProductSection.Category.Forms.InsertNewCategory;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Category.Commands.InsertNewCategory;

public interface IInsertNewCategoryService
{
    ResultDto<ResultInsertNewCategoryDto> InsertNewCategory(NewCategoryFrm reqFrm);
}