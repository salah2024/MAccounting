namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllUserGroupForCustomer;

public class ResultGetAllUserGroupForCustomerIraqDto
{
    public Guid CustomerGroupId { get; set; }
    public string Name { get; set; }
    public Guid? ParentId { get; set; }
    public bool IsNode { get; set; }
}