using Accounting.Application.Services.ProductSection.CategoryTranslate.Commands.InsertCategoryTranslate;
using Accounting.Application.Services.ProductSection.CategoryTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.CategoryTranslate.Commands.InsertCategoryTranslate;

public interface IInsertCategoryTranslateService
{
    ResultDto<ResultInsertCategoryTranslateDto> InsertCategoryTranslate(NewCategoryTranslateFrm reqFrm);
}