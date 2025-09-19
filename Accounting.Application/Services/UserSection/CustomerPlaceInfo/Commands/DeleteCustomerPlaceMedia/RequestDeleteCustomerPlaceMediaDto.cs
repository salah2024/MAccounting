namespace Accounting.Application.Services.UserSection.CustomerPlaceInfo.Commands.DeleteCustomerPlaceMedia;

public class RequestDeleteCustomerPlaceMediaDto
{
    public Guid MediaId { get; set; }
    public Guid CustomerPlaceId { get; set; }
}