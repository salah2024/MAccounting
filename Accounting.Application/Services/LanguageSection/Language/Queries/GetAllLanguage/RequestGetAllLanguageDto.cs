using Accounting.Common.Dto;

namespace Accounting.Application.Services.LanguageSection.Language.Queries.GetAllLanguage;

public class RequestGetAllLanguageDto
{

    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}