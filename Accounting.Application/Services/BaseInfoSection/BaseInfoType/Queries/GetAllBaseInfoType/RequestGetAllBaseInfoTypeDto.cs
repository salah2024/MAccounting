using Accounting.Common.Dto;

namespace Accounting.Application.Services.BaseInfoSection.BaseInfoType.Queries.GetAllBaseInfoType;

public class RequestGetAllBaseInfoTypeDto
{
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}