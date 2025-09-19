namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.InsertCustomerInGroup;

public class RequestInsertCustomerInGroupIraqDto
{
    public List<Guid> lstGroupId { get; set; }
    public Guid CustomerId { get; set; }
}