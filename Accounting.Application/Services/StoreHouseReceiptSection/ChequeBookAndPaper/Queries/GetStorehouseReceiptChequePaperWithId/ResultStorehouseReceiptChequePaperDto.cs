namespace Accounting.Application.Services.StoreHouseReceiptSection.ChequeBookAndPaper.Queries.GetStorehouseReceiptChequePaperWithId;



public class ResultStorehouseReceiptChequePaperDto
{
    public Guid ChequeBookId { get; set; }
    public Guid ChequePaperId { get; set; }
    public decimal Value { get; set; }
    public DateTime IssuanceDate { get; set; }
    public DateTime DueDate { get; set; }
    public bool IsChequeOfDay { get; set; }
}