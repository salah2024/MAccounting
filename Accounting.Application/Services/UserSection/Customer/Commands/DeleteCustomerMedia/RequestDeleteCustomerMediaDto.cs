namespace Accounting.Application.Services.UserSection.Customer.Commands.DeleteCustomerMedia;

public class RequestDeleteCustomerMediaDto
{
    public Guid MediaId { get; set; }
    public Guid CustomerId { get; set; }
}