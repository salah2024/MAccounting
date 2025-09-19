using Accounting.Application.Services.LanguageSection.LanguageKeyValue.Queries.GetAllLanguageKeyValueForCombo;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.LanguageSection.LanguageKeyValue.Queries.GetAllLanguageKeyValueForCombo;

public interface IGetAllLanguageKeyValueForComboService
{
    ResultDto<List<ResultGetAllLanguageKeyValueForComboDto>> GetAllLanguageKeyValueForCombo();
}