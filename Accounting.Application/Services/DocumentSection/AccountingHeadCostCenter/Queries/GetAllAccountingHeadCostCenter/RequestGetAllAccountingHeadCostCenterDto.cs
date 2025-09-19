using Accounting.Common.Dto;

namespace Accounting.Application.Services.DocumentSection.AccountingHeadCostCenter.Queries.GetAllAccountingHeadCostCenter;



public class RequestGetAllAccountingHeadCostCenterDto
{
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}