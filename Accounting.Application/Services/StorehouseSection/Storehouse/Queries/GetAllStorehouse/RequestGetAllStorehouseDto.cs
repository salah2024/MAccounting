using Accounting.Common.Dto;

namespace Accounting.Application.Services.StorehouseSection.Storehouse.Queries.GetAllStorehouse;

public class RequestGetAllStorehouseDto
{
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}