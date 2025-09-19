namespace Accounting.Application.Services.StoreHouseReceiptSection.ChequeBookAndPaper.Queries.GetAllChequeBook;

public class ResultGetAllChequeBookDto
{
    public Guid Id { get; set; }
    public string BankName { get; set; }
    public string AccountNumber { get; set; }
    public string ChequeTypeName { get; set; }
}