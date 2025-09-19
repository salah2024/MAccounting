namespace Accounting.Application.Services.UserSection.Customer.Commands.DeleteUserMedia;

public class RequestDeleteCustomerMediaDto
{
    public Guid MediaId { get; set; }
    public Guid UserInfoId { get; set; }
}