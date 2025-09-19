namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Forms;

public class InsertPayingTypeMixedChequePaperDto
{
    public Guid ChequePaperId { get; set; }
    public decimal Value { get; set; }
    public DateTime IssuanceDate { get; set; }
    public DateTime DueDate { get; set; }
    public bool IsChequeOfDay { get; set; }
}