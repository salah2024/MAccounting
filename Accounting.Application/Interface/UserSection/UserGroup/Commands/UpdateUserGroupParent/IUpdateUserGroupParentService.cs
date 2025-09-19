using Accounting.Application.Services.UserSection.UserGroup.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.UserGroup.Commands.UpdateUserGroupParent;

public interface IUpdateUserGroupParentService
{
    ResultDto UpdateUserGroupParent(UpdateUserGroupFrm reqFrm);
}