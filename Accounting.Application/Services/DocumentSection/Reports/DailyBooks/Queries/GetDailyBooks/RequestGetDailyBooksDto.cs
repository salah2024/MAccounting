namespace Accounting.Application.Services.DocumentSection.Reports.DailyBooks.Queries.GetDailyBooks;

public class RequestGetDailyBooksDto
{
    public DateTime FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}

