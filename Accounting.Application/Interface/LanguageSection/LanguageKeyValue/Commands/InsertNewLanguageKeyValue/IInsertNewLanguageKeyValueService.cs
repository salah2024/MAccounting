using Accounting.Application.Services.LanguageSection.LanguageKeyValue.Commands.InsertNewLanguageKeyValue;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.LanguageSection.LanguageKeyValue.Commands.InsertNewLanguageKeyValue;

public interface IInsertNewLanguageKeyValueService
{
    ResultDto<ResultLanguageKeyValueDto> InsertNewLanguageKeyValue(RequestLanguageKeyValueDto request);
}