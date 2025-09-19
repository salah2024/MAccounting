using Accounting.Application.Services.ProductSection.CategoryTranslate.Queries.GetAllCategoryTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.CategoryTranslate.Queries.GetAllCategoryTranslate;

public interface IGetAllCategoryTranslateService
{
    ResultDto<List<ResultGetAllCategoryTranslateDto>> GetAllCategoryTranslate(RequestGetAllCategoryTranslateDto Request);
}