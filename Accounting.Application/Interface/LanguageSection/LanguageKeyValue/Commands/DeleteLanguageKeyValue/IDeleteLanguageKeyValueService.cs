using Accounting.Application.Services.LanguageSection.LanguageKeyValue.Commands.DeleteLanguageKeyValue;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.LanguageSection.LanguageKeyValue.Commands.DeleteLanguageKeyValue;

public interface IDeleteLanguageKeyValueService
{
    ResultDto DeleteLanguageKeyValue(RequestDeleteLanguageKeyValueDto request);
}