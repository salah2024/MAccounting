using Accounting.Application.Services.ProductSection.Category.Forms.UpdateCategoryParent;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Category.Commands.UpdateCategoryParent;

public interface IUpdateCategoryParentService
{
    ResultDto UpdateCategoryParent(UpdateCategoryParentFrm reqFrm);
}