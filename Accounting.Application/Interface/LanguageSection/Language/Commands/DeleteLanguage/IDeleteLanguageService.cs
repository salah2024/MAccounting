using Accounting.Application.Services.LanguageSection.Language.Commands.DeleteLanguage;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.LanguageSection.Language.Commands.DeleteLanguage;

public interface IDeleteLanguageService
{
    ResultDto DeleteLanguage(RequestDeleteLanguageDto Request);
}