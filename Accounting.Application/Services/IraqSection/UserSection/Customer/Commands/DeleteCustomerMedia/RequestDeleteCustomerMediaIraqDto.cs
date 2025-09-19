namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.DeleteCustomerMedia;

public class RequestDeleteCustomerMediaIraqDto
{
    public Guid MediaId { get; set; }
    public Guid CustomerId { get; set; }
}