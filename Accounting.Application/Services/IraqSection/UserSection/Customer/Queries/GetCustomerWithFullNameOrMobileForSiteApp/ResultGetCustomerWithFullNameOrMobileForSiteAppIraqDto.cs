namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCustomerWithFullNameOrMobileForSiteApp;

public class ResultGetCustomerWithFullNameOrMobileForSiteAppIraqDto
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