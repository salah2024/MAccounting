using Accounting.Application.Services.UserSection.User.Queries.GetUserInfoRoles;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.User.Queries.GetUserInfoRoles;

public interface IGetUserInfoRolesService
{
    public ResultDto<List<ResultUserRolesDto>> GetRolesWithId(RequestUserRolesDto Request);
}