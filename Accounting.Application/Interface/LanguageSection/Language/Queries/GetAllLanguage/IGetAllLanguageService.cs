using Accounting.Application.Services.LanguageSection.Language.Queries.GetAllLanguage;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.LanguageSection.Language.Queries.GetAllLanguage;

public interface IGetAllLanguageService
{
    ResultDto<List<ResultGetAllLanguageDto>> GetAllLanguage(RequestGetAllLanguageDto request);
}