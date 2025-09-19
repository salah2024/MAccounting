namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptWithId;

public class InsertPayingTypeMixedChequePaperForGetSHRWithIdDto
{
    public Guid ChequePaperId { get; set; }
    public decimal Value { get; set; }
    public decimal ValueInBaseCurrency { get; set; }
    public DateTime IssuanceDate { get; set; }
    public DateTime DueDate { get; set; }
    public bool IsChequeOfDay { get; set; }
}
