using Accounting.Application.Services.UserSection.UserGroup.Commands.UpdateUserGroup;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.UserGroup.Commands.UpdateUserGroup;

public interface IUpdateUserGroupService
{
    ResultDto UpdateUserGroup(RequestUpdateUserGroupDto requestUpdateUserGroup);
}