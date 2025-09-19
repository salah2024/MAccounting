using Accounting.Application.Services.UserSection.User.Commands.RegisterUserAdminMoreInfo;
using Accounting.Application.Services.UserSection.User.Queries.GetAllUsersWithRoles;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.User.Queries.GetAllUserWithRoles;

public interface IGetAllUserWithRolesService
{
    ResultDto<List<ResultAllUsersDto>> GetAllUserWithRoles(RequestGetAllUsersWithRolesDto Request);
}