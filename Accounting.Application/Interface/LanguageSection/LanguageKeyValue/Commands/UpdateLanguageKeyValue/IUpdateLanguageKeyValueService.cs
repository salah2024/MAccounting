using Accounting.Application.Services.LanguageSection.LanguageKeyValue.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.LanguageSection.LanguageKeyValue.Commands.UpdateLanguageKeyValue;

public interface IUpdateLanguageKeyValueService
{
    ResultDto UpdateLanguageKeyValue(UpdateLanguageKeyValueFrm Request);
}