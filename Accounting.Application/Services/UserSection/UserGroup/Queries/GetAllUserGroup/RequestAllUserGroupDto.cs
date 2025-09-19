using Accounting.Common.Dto;

namespace Accounting.Application.Services.UserSection.UserGroup.Queries.GetAllUserGroup;

public class RequestAllUserGroupDto
{
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}