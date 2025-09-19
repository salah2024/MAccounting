using Accounting.Common.Dto;

namespace Accounting.Application.Interface.LanguageSection.Language.Queries.GetAllLanguageWithTranslate;

public interface IGetAllLanguageWithTranslateService
{
    ResultDto<Dictionary<string, object>> GetAllLanguageWithTranslate();
}