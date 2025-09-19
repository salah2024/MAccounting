using Accounting.Common.Dto;

namespace Accounting.Application.Services.LanguageSection.Language_LanguageKeyValue.Queries.GetLanguageAndLanguageKeyValueEqualAll;



public class RequestGetAllLanguageAndLanguageKeyValueEqualDto
{
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}