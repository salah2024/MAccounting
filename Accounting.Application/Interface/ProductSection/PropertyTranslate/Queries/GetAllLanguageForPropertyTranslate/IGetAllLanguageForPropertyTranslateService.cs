using Accounting.Application.Services.ProductSection.PropertyTranslate.Queries.GetAllLanguageForUserInsert;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.PropertyTranslate.Queries.GetAllLanguageForPropertyTranslate;

public interface IGetAllLanguageForPropertyTranslateService
{
    ResultDto<List<ResultGetAllLanguageForPropertyTranslateDto>> GetAllLanguageForPropertyTranslate();
}