namespace Accounting.Application.Services.StoreHouseReceiptSection.ChequeBookAndPaper.Forms;

public class UpdateStorehouseReceiptChequePaperFrm
{
    public Guid StorehouseReceiptChequePaperId { get; set; }
    public Guid ChequePaperId { get; set; }
    public decimal Value { get; set; }
    public DateTime IssuanceDate { get; set; }
    public DateTime DueDate { get; set; }
    public bool IsChequeOfDay { get; set; }
    public Guid OtherCurrencyId { get; set; }
}