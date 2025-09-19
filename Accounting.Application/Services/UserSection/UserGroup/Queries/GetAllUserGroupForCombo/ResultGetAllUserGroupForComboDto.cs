namespace Accounting.Application.Services.UserSection.UserGroup.Queries.GetAllUserGroupForCombo;

public class ResultGetAllUserGroupForComboDto
{
    public Guid UserGroupId { get; set; }
    public string Name { get; set; }
    public Guid? ParentId { get; set; }
}