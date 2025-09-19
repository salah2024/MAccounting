namespace Accounting.Application.Services.UserSection.Customer.Queries.GetAllUserGroupForCustomer;

public class ResultGetAllUserGroupForCustomerDto
{
    public Guid CustomerGroupId { get; set; }
    public string Name { get; set; }
    public Guid? ParentId { get; set; }
    public bool IsNode { get; set; }
}