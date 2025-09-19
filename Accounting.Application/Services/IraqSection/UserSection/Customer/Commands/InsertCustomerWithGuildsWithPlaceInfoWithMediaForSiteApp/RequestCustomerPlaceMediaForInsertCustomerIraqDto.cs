using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.InsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteApp;



public class RequestCustomerPlaceMediaForInsertCustomerIraqDto
{
    public Guid MediaTypeId { get; set; }
    public string Description { get; set; }
    public List<IFormFile> File { get; set; }
}