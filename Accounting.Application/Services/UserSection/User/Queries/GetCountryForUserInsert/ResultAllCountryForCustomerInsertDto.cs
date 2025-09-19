namespace Accounting.Application.Services.UserSection.User.Queries.GetCountryForUserInsert;

public class ResultAllCountryForUserInsertDto
{
    public Guid CountryId { get; set; }
    public string Name { get; set; }
    public int Priority { get; set; }
}