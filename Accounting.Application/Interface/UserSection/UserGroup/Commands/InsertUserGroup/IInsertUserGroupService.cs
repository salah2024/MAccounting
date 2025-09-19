using Accounting.Application.Services.UserSection.UserGroup.Commands.InsertUserGroup;
using Accounting.Application.Services.UserSection.UserGroup.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.UserGroup.Commands.InsertUserGroup;

public interface IInsertUserGroupService
{
    ResultDto<ResultInsertUserGroupDto> InsertUserGroup(UserGroupFrm userGroupFrm);
}