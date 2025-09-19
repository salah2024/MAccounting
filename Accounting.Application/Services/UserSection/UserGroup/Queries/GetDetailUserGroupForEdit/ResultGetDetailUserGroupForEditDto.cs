namespace Accounting.Application.Services.UserSection.UserGroup.Queries.GetDetailUserGroupForEdit;

public class ResultGetDetailUserGroupForEditDto
{
    public Guid UserGroupId { get; set; }
    public string Name { get; set; }
    public string Color { get; set; }
    public string Description { get; set; }
    public Guid? ParentId { get; set; }
}