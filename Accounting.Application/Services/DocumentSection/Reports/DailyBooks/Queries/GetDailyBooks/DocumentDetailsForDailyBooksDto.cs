namespace Accounting.Application.Services.DocumentSection.Reports.DailyBooks.Queries.GetDailyBooks;

public class DocumentDetailsForDailyBooksDto
{
    public string AccountHeadCode { get; set; }
    public string AccountHeadName { get; set; }
    public decimal? DebtorAmount { get; set; }
    public decimal CreditorAmount { get; set; }
    public string Description { get; set; }

}

