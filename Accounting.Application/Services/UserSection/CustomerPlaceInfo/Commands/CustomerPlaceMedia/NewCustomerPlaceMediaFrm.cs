using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.UserSection.CustomerPlaceInfo.Commands.CustomerPlaceMedia;

public class NewCustomerPlaceMediaFrm
{
    public Guid CustomerPlaceId { get; set; }
    public Guid MediaTypeId { get; set; }
    public string Description { get; set; }
    public List<IFormFile> File { get; set; }
}