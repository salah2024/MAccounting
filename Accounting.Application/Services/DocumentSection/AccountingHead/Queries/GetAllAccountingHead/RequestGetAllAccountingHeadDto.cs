using Accounting.Common.Dto;

namespace Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllAccountingHead;

public class RequestGetAllAccountingHeadDto
{
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}