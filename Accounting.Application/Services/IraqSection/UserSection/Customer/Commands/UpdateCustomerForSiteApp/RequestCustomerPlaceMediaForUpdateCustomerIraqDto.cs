using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.UpdateCustomerForSiteApp;

public class RequestCustomerPlaceMediaForUpdateCustomerIraqDto
{
    public Guid MediaTypeId { get; set; }
    public string Description { get; set; }
    public List<IFormFile> File { get; set; }
}