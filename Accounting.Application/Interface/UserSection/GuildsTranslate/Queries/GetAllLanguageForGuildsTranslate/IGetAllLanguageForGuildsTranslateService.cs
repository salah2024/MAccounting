using Accounting.Application.Services.UserSection.GuildsTranslate.Queries.GetAllLanguageFotGuildsTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.GuildsTranslate.Queries.GetAllLanguageForGuildsTranslate;

public interface IGetAllLanguageForGuildsTranslateService
{
    ResultDto<List<ResultGetAllLanguageForGuildsTranslateDto>> GetAllLanguagesForGuildsTranslate();
}