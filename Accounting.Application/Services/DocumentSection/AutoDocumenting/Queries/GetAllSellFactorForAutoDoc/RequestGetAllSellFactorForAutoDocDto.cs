using Accounting.Common.Dto;

namespace Accounting.Application.Services.DocumentSection.AutoDocumenting.Queries.GetAllSellFactorForAutoDoc;

public class RequestGetAllSellFactorForAutoDocDto
{
    public Guid? UserId { get; set; }
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}
