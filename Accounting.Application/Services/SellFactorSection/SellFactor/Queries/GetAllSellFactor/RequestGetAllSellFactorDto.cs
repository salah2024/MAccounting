using Accounting.Common.Dto;

namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllSellFactor;

public class RequestGetAllSellFactorDto
{
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}