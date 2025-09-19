using Accounting.Common.Dto;

namespace Accounting.Application.Services.UserSection.User.Commands.RegisterUserAdminMoreInfo;

public class RequestGetAllUsersWithRolesDto
{
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}