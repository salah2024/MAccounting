using Accounting.Application.Services.ProductSection.Category.Commands.UpdateActiveDeActiveCategory;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Category.Commands.UpdateActiveDeActiveCategory;

public interface IUpdateActiveDeActiveCategoryService
{
    ResultDto UpdateActiveDeActiveCategory(UpdateActiveDeActiveCategoryFrm reqFrm);
}