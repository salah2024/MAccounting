using Accounting.Common.Dto;

namespace Accounting.Application.Services.UserSection.Role.Queries.GetAllRoles;

public class RequestAllRolesDto
{
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }

}