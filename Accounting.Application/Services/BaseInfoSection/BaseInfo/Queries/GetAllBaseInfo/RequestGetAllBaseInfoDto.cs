using Accounting.Common.Dto;

namespace Accounting.Application.Services.BaseInfoSection.BaseInfo.Queries.GetAllBaseInfo;

public class RequestGetAllBaseInfoDto
{
    public Guid BaseInfoTypeId { get; set; }
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}