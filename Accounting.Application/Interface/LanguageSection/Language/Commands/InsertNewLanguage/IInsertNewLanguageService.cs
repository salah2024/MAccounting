using Accounting.Application.Services.LanguageSection.Language.Commands.InsertNewLanguage;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.LanguageSection.Language.Commands.InsertNewLanguage;

public interface IInsertNewLanguageService
{
    ResultDto<ResultLanguageDto> InsertNewLanguage(RequestLanguageDto request);
}