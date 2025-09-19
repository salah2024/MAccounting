namespace Accounting.Application.Services.UserSection.Visitor.Queries.GetAllUserGroupForVisitor;

public class ResultGetAllUserGroupForVisitorDto
{
    public Guid VisitorGroupId { get; set; }
    public string Name { get; set; }
    public Guid? ParentId { get; set; }
    public bool IsNode { get; set; }
}