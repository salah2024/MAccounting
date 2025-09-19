using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.UserSection.Customer.Commands.InsertCustomerMedia;

public class NewCustomerMediaFrm
{
    public Guid CustomerId { get; set; }
    public Guid MediaTypeId { get; set; }
    public string Description { get; set; }
    public List<IFormFile> File { get; set; }
}