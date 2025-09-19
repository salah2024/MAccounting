using Accounting.Common.Dto;

namespace Accounting.Application.Services.LanguageSection.Language_LanguageKeyValue.Queries.GetLanguageAndLanguageKeyValueEqualWithLanguageName;



public class RequestLanguageAndLanguageKeyValueLanguageNameDto
{
    public string LanguageName { get; set; }
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}