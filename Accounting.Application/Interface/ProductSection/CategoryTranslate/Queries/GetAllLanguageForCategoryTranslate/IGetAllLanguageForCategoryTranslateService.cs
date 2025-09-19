using Accounting.Application.Services.UserSection.User.Queries.GetAllLanguageForUserInsert;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.CategoryTranslate.Queries.GetAllLanguageForCategoryTranslate;

public interface IGetAllLanguageForCategoryTranslateService
{
    ResultDto<List<ResultGetAllLanguageForCategoryTranslateDto>> GetAllLanguageForCategoryTranslate();
}