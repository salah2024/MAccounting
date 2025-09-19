namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptWithId;

public class PayingTypeMixedDto
{
    public Guid PayingTypeId { get; set; }
    public Guid StoreHouseReceiptPayingTypeMixedId { get; set; }
    public decimal ValuePrice { get; set; }
    public decimal ValuePriceInBaseCurrency { get; set; }
    public string PayingTypeName { get; set; }
    /// <summary>
    /// شماره پیگیری رسید
    /// </summary>
    public string? NumOfDoc { get; set; }
    public List<PayingTypeMixedStorehouseReceiptDocsForGetSHRWithIdDto> lstSHRDocs { get; set; }
    public List<AccountingHeadStoreHouseReceiptPayingTypeMixedForGetSHRWithIdDto>? lstAHSHRPM { get; set; }
    public List<InsertPayingTypeMixedChequePaperForGetSHRWithIdDto>? lstPayingTypeMixChequePaper { get; set; }
}
