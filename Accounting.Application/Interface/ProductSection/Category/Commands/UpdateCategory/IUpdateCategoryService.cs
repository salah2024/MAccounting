using Accounting.Application.Services.ProductSection.Category.Forms.UpdateCategory;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Category.Commands.UpdateCategory;

public interface IUpdateCategoryService
{
    ResultDto UpdateCategory(UpdateCategoryFrm reqFrm);
}