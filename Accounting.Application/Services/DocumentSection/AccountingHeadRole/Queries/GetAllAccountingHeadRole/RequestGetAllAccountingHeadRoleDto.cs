using Accounting.Common.Dto;

namespace Accounting.Application.Services.DocumentSection.AccountingHeadRole.Queries.GetAllAccountingHeadRole;

public class RequestGetAllAccountingHeadRoleDto
{
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}