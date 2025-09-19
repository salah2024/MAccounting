namespace Accounting.Application.Services.UserSection.UserGroup.Commands.UpdateUserGroupParent;

public class RequestCheckValidParentIdForUpdateUserGroup
{
    public Guid UserGroupId { get; set; }
    public Guid? ParentId { get; set; }
}