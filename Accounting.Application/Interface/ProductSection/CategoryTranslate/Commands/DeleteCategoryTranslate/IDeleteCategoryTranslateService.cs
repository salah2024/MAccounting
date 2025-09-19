using Accounting.Application.Services.ProductSection.CategoryTranslate.Commands.DeleteCategoryTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.CategoryTranslate.Commands.DeleteCategoryTranslate;

public interface IDeleteCategoryTranslateService
{
    ResultDto DeleteCategoryTranslate(RequestDeleteCategoryTranslateDto request);
}