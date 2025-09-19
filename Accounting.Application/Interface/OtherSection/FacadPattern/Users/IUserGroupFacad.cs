using Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAllAccountingHead;
using Accounting.Application.Interface.UserSection.UserGroup.Commands.DeleteUserGroup;
using Accounting.Application.Interface.UserSection.UserGroup.Commands.InsertUserGroup;
using Accounting.Application.Interface.UserSection.UserGroup.Commands.UpdateUserGroup;
using Accounting.Application.Interface.UserSection.UserGroup.Commands.UpdateUserGroupParent;
using Accounting.Application.Interface.UserSection.UserGroup.Queries.GetAllUserGroupForCheckBox;
using Accounting.Application.Interface.UserSection.UserGroup.Queries.GetAllUserGroupForCombo;
using Accounting.Application.Interface.UserSection.UserGroup.Queries.GetDetailUserGroupForEdit;
using Accounting.Application.Interface.UserSection.UserGroup.Queries.GetUserGroupForDetails;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Users;

public interface IUserGroupFacad
{
    IGetAllUserGroupForComboService getAllUserGroupForComboService { get; }
    IInsertUserGroupService insertUserGroupService { get; }
    IUpdateUserGroupService updateUserGroupService { get; }
    IDeleteUserGroupService deleteUserGroupService { get; }
    IGetDetailUserGroupForEditService getDetailUserGroupForEditService { get; }
    IGetAllUserGroupService getAllUserGroupService { get; }
    IGetUserGroupForDetailsService getUserGroupForDetailsService { get; }
    IGetAllUserGroupForCheckBoxService getAllUserGroupForCheckBoxService { get; }
    IUpdateUserGroupParentService updateUserGroupParentService { get; }
}