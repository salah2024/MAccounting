namespace Accounting.Application.Services.UserSection.Visitor.Commands.InsertVisitorInGroup;

public class RequestInsertVisitorInGroupDto
{
    public List<Guid> lstGroupId { get; set; }
    public Guid VisitorId { get; set; }
}