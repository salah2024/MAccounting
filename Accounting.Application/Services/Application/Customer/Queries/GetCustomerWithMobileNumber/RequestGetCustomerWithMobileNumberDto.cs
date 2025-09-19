namespace Accounting.Application.Services.Application.Customer.Queries.GetCustomerWithMobileNumber;

public class RequestGetCustomerWithMobileNumberDto
{
    public Guid? CustomerId { get; set; }
    public string MobileNumber { get; set; }
}