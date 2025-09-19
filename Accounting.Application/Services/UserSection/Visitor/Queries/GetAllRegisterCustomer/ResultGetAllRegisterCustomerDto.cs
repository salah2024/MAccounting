namespace Accounting.Application.Services.UserSection.Visitor.Queries.GetAllRegisterCustomer;

public class ResultGetAllRegisterCustomerDto
{
    public Guid CustomerId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Mobile { get; set; }
    public bool Gender { get; set; }
    public int PlaceInfoCount { get; set; }
    public string FullName()
    {
        return this.FirstName + " " + this.LastName;
    }
    public DateTime InsertDate { get; set; }
}