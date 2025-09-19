using Accounting.Application.Services.UserSection.UserGroup.Commands.DeleteUserGroup;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.UserGroup.Commands.DeleteUserGroup;

public interface IDeleteUserGroupService
{
    ResultDto DeleteUserGroup(RequestDeleteUserGroupDto requestDeleteUserGroupDto);
}