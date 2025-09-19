using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.InsertCustomerMedia;

public class NewCustomerMediaIraqFrm
{
    public Guid CustomerId { get; set; }
    public Guid MediaTypeId { get; set; }
    public string Description { get; set; }
    public List<IFormFile> File { get; set; }
}