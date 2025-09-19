using Accounting.Application.Services.ProductSection.BrandTranslate.Queries.GetAllLanguageForBrandTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.BrandTranslate.Queries.GetAllLanguageForBrandTranslate;

public interface IGetAllLanguageForBrandTranslateService
{
    ResultDto<List<ResultGetAllLanguageForBrandTranslateDto>> GetAllLanguageForBrandTranslate();
}