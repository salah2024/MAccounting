namespace Accounting.Application.Services.UserSection.User.Queries.GetAllUserGroupForUser;

public class ResultGetAllUserGroupForUserDto
{
    public Guid UserGroupId { get; set; }
    public string Name { get; set; }
    public Guid? ParentId { get; set; }
    public bool IsNode { get; set; }
}