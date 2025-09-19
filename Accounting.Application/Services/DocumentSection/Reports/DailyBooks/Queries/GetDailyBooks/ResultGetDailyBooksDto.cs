namespace Accounting.Application.Services.DocumentSection.Reports.DailyBooks.Queries.GetDailyBooks;

public class ResultGetDailyBooksDto
{
    public decimal AllCreditorAmount { get; set; }
    public decimal AllDebtorAmount { get; set; }
    public List<GetDailyBooksDto> lstGetDailyBooks { get; set; }

}

