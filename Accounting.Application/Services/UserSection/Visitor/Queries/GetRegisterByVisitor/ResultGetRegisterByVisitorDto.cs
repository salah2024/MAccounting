namespace Accounting.Application.Services.UserSection.Visitor.Queries.GetRegisterByVisitor;

public class ResultGetRegisterByVisitorDto
{
    public Guid CustomerId { get; set; }
    public string FullName { get; set; }
    public int Count { get; set; }
}