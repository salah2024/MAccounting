namespace Accounting.Application.Services.UserSection.Customer.Queries.GetCountryForCustomerInsert;

public class ResultAllCountryForCustomerInsertDto
{
    public Guid CountryId { get; set; }
    public string Name { get; set; }
    public int Priority { get; set; }
}