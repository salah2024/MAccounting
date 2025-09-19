using Accounting.Application.Services.LanguageSection.Language.Queries.GetAllLanguageForCombo;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.LanguageSection.Language.Queries.GetAllLanguageForCombo;

public interface IGetAllLanguageForComboService
{
    public ResultDto<List<ResultGetAllLanguageForComboDto>> GetAllLanguageForCombo();
}