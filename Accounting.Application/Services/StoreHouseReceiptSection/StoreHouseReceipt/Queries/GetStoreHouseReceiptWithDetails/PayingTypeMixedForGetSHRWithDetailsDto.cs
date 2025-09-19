namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptWithDetails;

public class PayingTypeMixedForGetSHRWithDetailsDto
{
    public string PayingTypeName { get; set; }
    public decimal ValuePrice { get; set; }
    public decimal ValuePriceInBaseCurrency { get; set; }
    public List<PayingTypeMixedStorehouseReceiptDocsForGetSHRWithDetailsDto> lstSHRDocs { get; set; }
    public List<AccountingHeadStoreHouseReceiptPayingTypeMixedForGetSHRWithDetailsDto> lstAHSHRPM { get; set; }
    public List<InsertPayingTypeMixedChequePaperForGetSHRWithDetailsDto>? lstPayingTypeMixChequePaper { get; set; }
}