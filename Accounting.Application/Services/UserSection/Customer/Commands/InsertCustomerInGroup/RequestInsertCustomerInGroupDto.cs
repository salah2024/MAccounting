namespace Accounting.Application.Services.UserSection.Customer.Commands.InsertCustomerInGroup;

public class RequestInsertCustomerInGroupDto
{
    public List<Guid> lstGroupId { get; set; }
    public Guid CustomerId { get; set; }
}