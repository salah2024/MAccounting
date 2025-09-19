using Accounting.Common.Dto;

namespace Accounting.Application.Services.LanguageSection.Language_LanguageKeyValue.Queries.GetLanguageAndLanguageKeyValueEqualWithLanguageId;



public class RequestLanguageAndLanguageKeyValueWithLanguageIdDto
{
    public Guid LanguageId { get; set; }
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}