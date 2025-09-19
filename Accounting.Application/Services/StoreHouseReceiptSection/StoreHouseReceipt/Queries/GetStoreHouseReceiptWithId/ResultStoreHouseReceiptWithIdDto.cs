namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptWithId;

public class ResultStoreHouseReceiptWithIdDto
{
    public string Code { get; set; }
    public DateTime StoreHouseReceiptDate { get; set; }
    public string SupplierFactorCode { get; set; }
    public DateTime ReceiptDate { get; set; }
    public Guid StoreHouseReceiptTypeId { get; set; }
    public Guid? UserInfoId { get; set; }
    public decimal OffOnStoreHouseReceipt { get; set; }
    public decimal OffOnStoreHouseReceiptInBaseCurrency { get; set; }
    public Guid? OffOnStoreHouseReceiptTypeId { get; set; }
    public string? OffOnStoreHouseReceiptTypeLabel { get; set; }
    public Guid? CarryPriceTypeId { get; set; }
    public decimal CarryPrice { get; set; }
    public decimal CarryPriceInBaseCurrency { get; set; }
    public decimal? AllPrice { get; set; }
    public decimal? AllPriceInBaseCurrency { get; set; }
    public decimal? AllPriceWithFactorOff { get; set; }
    public decimal? AllPriceWithFactorOffInBaseCurrency { get; set; }
    public long? CountOfProductModel { get; set; }
    public Guid StoreHouseReceiptPayingTypeId { get; set; }
    public string? OtherCurrencyTypeName { get; set; }
    public Guid? OtherCurrencyTypeId { get; set; }
    public string PayingTypeName { get; set; }
    public long? DocumentNumber { get; set; }
    public string? Description { get; set; }
    public bool? IsCarryPriceByOur { get; set; }
    public bool? Confirm { get; set; }
    /// <summary>
    /// شماره پیگیری رسید
    /// </summary>
    public string? NumOfDoc { get; set; }
    //public List<StorehouseReceiptDocsForGetSHRWithIdDto>? lstSHRDocs { get; set; }
    public List<PayingTypeMixedDto>? lstPayingTypeMix { get; set; }
    public List<AccountingHeadForStoreHouseReceiptDto>? lstAccountingHeadForStoreHouseReceipt { get; set; }
    public List<ChequePaperForGetStorehouseReceiptWithIdDto>? lstStorehouseReceiptChequePaper { get; set; }
}

public class ChequePaperForGetStorehouseReceiptWithIdDto
{
    public Guid ChequePaperId { get; set; }
    public decimal Value { get; set; }
    public decimal ValueInCurrencyBase { get; set; }
    public DateTime IssuanceDate { get; set; }
    public DateTime DueDate { get; set; }
    public bool IsChequeOfDay { get; set; }
}
