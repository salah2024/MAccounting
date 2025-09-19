namespace Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllSumDocumentDetailsForAHSelected;

public class ResultGetAllSumDocumentDetailsForAHSelectedDto
{
    public Decimal Debtor { get; set; } 
    public Decimal Creditor { get; set; }
    public Decimal Balance { get; set; }

}