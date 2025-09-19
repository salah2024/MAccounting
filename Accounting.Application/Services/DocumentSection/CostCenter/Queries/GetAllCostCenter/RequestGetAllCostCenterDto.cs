using Accounting.Common.Dto;

namespace Accounting.Application.Services.DocumentSection.CostCenter.Queries.GetAllCostCenter;

public class RequestGetAllCostCenterDto
{
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}