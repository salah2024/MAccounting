namespace Accounting.Application.Services.UserSection.Visitor.Commands.DeleteVisitorMedia;

public class RequestDeleteVisitorMediaDto
{
    public Guid MediaId { get; set; }
    public Guid VisitorId { get; set; }
}