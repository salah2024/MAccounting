using Accounting.Application.Services.UserSection.User.Queries.GetUserInfoUserGroups;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.User.Queries.GetUserInfoUserGroups;

public interface IGetUserInfoUserGroupsService
{
    ResultDto<List<ResultUserInfoUserGroupsDto>> GetUserInfoUserGroups(RequestUserInfoUserGroupsDto Request);
}