namespace Accounting.Application.Services.DocumentSection.Reports.DailyBooks.Queries.ReportDailyBooks;

public class ResultDocumentDetailsForDailyBooksDto
{
    public DateTime Date { get; set; }
    public int Day { get; set; }
    public int Month { get; set; }
    public long Number { get; set; }
    public string Comment { get; set; }
    public string AccountHeadCode { get; set; }
    public string AccountHeadName { get; set; }
    public decimal? DebtorAmount { get; set; }
    public decimal CreditorAmount { get; set; }
    public decimal Remain { get; set; }
    public string Description { get; set; }
    public string FullName { get; set; }
}
