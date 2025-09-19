using Accounting.Application.Services.UserSection.User.Commands.InsertUserInfoUserGroup;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.User.Commands.InsertUserInfoUserGroup;

public interface IInsertUserInfoUserGroupsService
{
    ResultDto InsertUserInfoUserGroups(RequestUserInfoUserGroupListForInsertDto Request);
}