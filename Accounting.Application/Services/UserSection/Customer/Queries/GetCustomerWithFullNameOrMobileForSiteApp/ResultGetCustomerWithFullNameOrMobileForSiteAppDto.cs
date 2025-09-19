namespace Accounting.Application.Services.UserSection.Customer.Queries.GetCustomerWithFullNameOrMobileForSiteApp;

public class ResultGetCustomerWithFullNameOrMobileForSiteAppDto
{
		
    public Guid Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Mobile { get; set; }
    public string NationalCode { get; set; }
    public bool Gender { get; set; }
    public DateTime? BirthDate { get; set; }
    public Guid lstGild { get; set; }
}