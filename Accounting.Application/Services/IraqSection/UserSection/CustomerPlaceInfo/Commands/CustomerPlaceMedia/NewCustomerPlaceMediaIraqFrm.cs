using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.CustomerPlaceMedia;

public class NewCustomerPlaceMediaIraqFrm
{
    public Guid CustomerPlaceId { get; set; }
    public Guid MediaTypeId { get; set; }
    public string Description { get; set; }
    public List<IFormFile> File { get; set; }
}