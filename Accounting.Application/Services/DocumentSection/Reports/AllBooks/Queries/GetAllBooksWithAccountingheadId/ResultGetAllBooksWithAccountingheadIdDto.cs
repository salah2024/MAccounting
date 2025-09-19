namespace Accounting.Application.Services.DocumentSection.Reports.AllBooks.Queries.GetAllBooksWithAccountingheadId;

public class ResultGetAllBooksWithAccountingheadIdDto
{
    public List<AllBooksWithAccountingheadIdDto> lstAllBooksWithAccountingheadId { get; set; }
    public decimal AllDebtorAmount { get; set; }
    public decimal AllCreditorAmount { get; set; }
    public decimal CurrentDebtorAmount { get; set; }
    public decimal CurrentCreditorAmount { get; set; }
    public string CurrencyName { get; set; }

}
