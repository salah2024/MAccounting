using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.UserSection.Visitor.Commands.InsertVisitorMedia;

public class NewVisitorMediaFrm
{
    public Guid VisitorId { get; set; }
    public Guid MediaTypeId { get; set; }
    public string Description { get; set; }
    public List<IFormFile> File { get; set; }
}