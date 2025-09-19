using Accounting.Application.Services.LanguageSection.Language.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.LanguageSection.Language.Commands.UpdateLanguage;

public interface IUpdateLanguageService
{
    ResultDto UpdateLanguage(UpdateLanguageFrm Request);
}