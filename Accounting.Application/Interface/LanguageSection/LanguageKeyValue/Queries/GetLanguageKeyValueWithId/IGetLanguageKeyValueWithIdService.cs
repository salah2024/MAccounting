using Accounting.Application.Services.LanguageSection.LanguageKeyValue.Queries.GetLanguageKeyValueWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.LanguageSection.LanguageKeyValue.Queries.GetLanguageKeyValueWithId;

public interface IGetLanguageKeyValueWithIdService
{
    public ResultDto<ResultLanguageKeyValueWithIdDto> GetLanguageKeyValueWithId(RequestLanguageKeyValueWithIdDto request);
}