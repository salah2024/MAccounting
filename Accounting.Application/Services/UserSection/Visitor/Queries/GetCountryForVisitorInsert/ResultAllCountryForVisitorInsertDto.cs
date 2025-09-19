namespace Accounting.Application.Services.UserSection.Visitor.Queries.GetCountryForVisitorInsert;

public class ResultAllCountryForVisitorInsertDto
{
    public Guid CountryId { get; set; }
    public string Name { get; set; }
    public int Priority { get; set; }
}