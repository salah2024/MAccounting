using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.UserSection.Customer.Commands.InsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteApp;



public class RequestCustomerPlaceMediaForInsertCustomerDto
{
    public Guid MediaTypeId { get; set; }
    public string Description { get; set; }
    public List<IFormFile> File { get; set; }
}