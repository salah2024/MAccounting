namespace Accounting.Application.Services.DocumentSection.Reports.AllBooks.Queries.GetAllBooksWithAccountingheadId;

public class RequestGetAllBooksWithAccountingheadIdDto
{
    public Guid? AccountingHeadId { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}
