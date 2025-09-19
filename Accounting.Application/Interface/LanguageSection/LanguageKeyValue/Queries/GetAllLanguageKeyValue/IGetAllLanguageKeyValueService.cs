using Accounting.Application.Services.LanguageSection.LanguageKeyValue.Queries.GetAllLanguageKeyValue;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.LanguageSection.LanguageKeyValue.Queries.GetAllLanguageKeyValue;

public interface IGetAllLanguageKeyValueService
{
    ResultDto<List<ResultAllLanguageKeyValueDto>> GetAllLanguageKeyValue(RequestGetAllLanguageKeyValueDto Request);
}