namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Reports.ReportStoreHouseReceipt;

public class ReportInsertPayingTypeMixedChequePaperForGetSHRDto
{
    public Guid StoreHouseReceiptPayingTypeMixedId { get; set; }
    public string PayingTypeName { get; set; }
    public Guid ChequePaperId { get; set; }
    public decimal Value { get; set; }
    public string IssuanceDate { get; set; }
    public string DueDate { get; set; }
    public string SerialNumber { get; set; }
    public string ShenaseSayadi { get; set; }
    public string AccountNum { get; set; }
    public string IsChequeOfDay { get; set; }
    public string BankName { get; set; }
}

