namespace Accounting.Application.Services.DocumentSection.Reports.DailyBooks.Queries.GetDailyBooks;

public class GetDailyBooksDto
{

    //public DateTime Date { get; set; }
    //public int Day { get; set; }
    //public int Month { get; set; }
    //public long Number { get; set; }
    //public string AccountHeadCode { get; set; }
    //public string AccountHeadName { get; set; }
    //public string Description { get; set; }
    //public List<decimal> lst { get; set; }
    //public List<DocumentDetailsForDailyBooksDto> lstDocumentDetails { get; set; }
    //public Guid AccountingHeadId { get; set; }
    //public string ParentName { get; set; }
    public DateTime Date { get; set; }
    public long Number { get; set; }
    public string Description { get; set; }
    public List<DocumentDetailsForDailyBooksDto> lstDocumentDetails { get; set; }
}
