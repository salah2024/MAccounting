using Accounting.Common.Dto;

namespace Accounting.Application.Services.SellFactorSection.SellFactorReturn.Queries.GetAllSellFactorReturn;

public class RequestGetAllSellFactorReturnDto
{
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}