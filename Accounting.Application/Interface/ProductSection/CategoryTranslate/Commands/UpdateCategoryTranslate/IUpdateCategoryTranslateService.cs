using Accounting.Application.Services.ProductSection.CategoryTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.CategoryTranslate.Commands.UpdateCategoryTranslate;

public interface IUpdateCategoryTranslateService
{
    ResultDto UpdateCategoryTranslate(UpdateCategoryTranslateFrm reqFrm);
}