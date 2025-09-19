using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.UserSection.Customer.Commands.UpdateCustomerForSiteApp;

public class RequestCustomerPlaceMediaForUpdateCustomerDto
{
    public Guid MediaTypeId { get; set; }
    public string Description { get; set; }
    public List<IFormFile> File { get; set; }
}