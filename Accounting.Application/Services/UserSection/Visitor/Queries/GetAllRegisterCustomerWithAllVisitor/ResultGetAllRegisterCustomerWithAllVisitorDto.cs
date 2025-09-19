namespace Accounting.Application.Services.UserSection.Visitor.Queries.GetAllRegisterCustomerWithAllVisitor;

public class ResultGetAllRegisterCustomerWithAllVisitorDto
{
    public Guid CustomerId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string FullName()
    {
        return this.FirstName + " " + this.LastName;
    }
}