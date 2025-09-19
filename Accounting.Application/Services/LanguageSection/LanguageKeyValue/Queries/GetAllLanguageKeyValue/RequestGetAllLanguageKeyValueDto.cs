using Accounting.Common.Dto;

namespace Accounting.Application.Services.LanguageSection.LanguageKeyValue.Queries.GetAllLanguageKeyValue;

public class RequestGetAllLanguageKeyValueDto
{
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}