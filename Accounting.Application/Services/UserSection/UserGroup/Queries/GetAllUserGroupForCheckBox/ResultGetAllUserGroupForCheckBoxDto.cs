namespace Accounting.Application.Services.UserSection.UserGroup.Queries.GetAllUserGroupForCheckBox;

public class ResultGetAllUserGroupForCheckBoxDto
{
    public Guid UserGroupId { get; set; }
    public string Name { get; set; }
    public Guid? ParentId { get; set; }
}