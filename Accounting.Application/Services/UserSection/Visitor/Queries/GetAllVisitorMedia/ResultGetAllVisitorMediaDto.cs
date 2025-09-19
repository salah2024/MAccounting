namespace Accounting.Application.Services.UserSection.Visitor.Queries.GetAllVisitorMedia;

public class ResultGetAllVisitorMediaDto
{
    public Guid VisitorId { get; set; }
    public Guid MediaId { get; set; }
    public string FilePath { get; set; }
    public string FileName { get; set; }
    public string MediaTypeName { get; set; }
    public int Order { get; set; }
}