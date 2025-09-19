namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptWithDetails;

public class ResultStoreHouseReceiptWithDetailsDto
{
    public string Code { get; set; }
    public DateTime StoreHouseReceiptDate { get; set; }
    public string SupplierFactorCode { get; set; }
    public DateTime ReceiptDate { get; set; }
    public string StoreHouseReceiptTypeName { get; set; }
    public string UserFullName { get; set; }
    public decimal OffOnStoreHouseReceipt { get; set; }
    public decimal OffOnStoreHouseReceiptInBaseCurrency { get; set; }
    public string OffOnStoreHouseReceiptTypeName { get; set; }
    public string CarryPriceTypeName { get; set; }
    public decimal CarryPrice { get; set; }
    public decimal CarryPriceInBaseCurrency { get; set; }
    public string StoreHouseReceiptPayingTypeName { get; set; }
    public string OtherCurrencyTypeName { get; set; }
    public string PayingTypeName { get; set; }
    public List<StorehouseReceiptDocsForGetSHRWithDetailsDto> lstSHRDocs { get; set; }
    public List<PayingTypeMixedForGetSHRWithDetailsDto>? lstPayingTypeMix { get; set; }
    public List<AccountingHeadForGetSHRWithDetailsDto> lstAccountingHeadForStoreHouseReceipt { get; set; }
}