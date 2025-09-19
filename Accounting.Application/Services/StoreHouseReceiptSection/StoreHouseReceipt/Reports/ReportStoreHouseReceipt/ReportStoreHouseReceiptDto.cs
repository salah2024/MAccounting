namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Reports.ReportStoreHouseReceipt;

public class ReportStoreHouseReceiptDto
{
    public string Code { get; set; }
    public string StoreHouseReceiptDate { get; set; }
    public string SupplierFactorCode { get; set; }
    public string ReceiptDate { get; set; }
    public string StoreHouseReceiptTypeName { get; set; }
    public string? SellerName { get; set; }
    public decimal OffOnStoreHouseReceipt { get; set; }
    public string OffOnStoreHouseReceiptTypeName { get; set; }
    public string OffOnStoreHouseReceiptTypeNameShow { get; set; }
    public decimal CarryPrice { get; set; }
    public long? Count { get; set; }
    public string StoreHouseReceiptPayingTypeName { get; set; }
    public string StoreHouseReceiptPayingTypeBase { get; set; }
    public string? OtherCurrencyTypeName { get; set; }
    public Guid? OtherCurrencyTypeId { get; set; }
    public string PayingTypeName { get; set; }
    public string ActiveCurrency { get; set; }
    public long? DocumentNumber { get; set; }
    public string? Description { get; set; }
    public string IsCarryPriceByOur { get; set; }
    public decimal? FinalPrice { get; set; }
    public decimal? FinalPriceWithOutOff { get; set; }
    public string TaxAndTollTitle { get; set; }
    public string? TaxAndTollTypeName { get; set; }
    /// <summary>
    /// شماره پیگیری رسید
    /// </summary>
    public string? NumOfDoc { get; set; }
    public List<ReportPayingTypeMixedDto>? lstPayingTypeMix { get; set; }
    public List<ReportProductModelStoreHouseReceiptDto>? lstPM { get; set; }
    public List<ReportAccountingHeadForStoreHouseReceiptDto>? lstAccountingHeadForStoreHouseReceipt { get; set; }
    public List<ReportAccountingHeadForStoreHouseReceiptForPayingTypeMixDto>? lstAccountingHeadForPayingTypeMix { get; set; }
    public List<ReportInsertPayingTypeMixedChequePaperForGetSHRDto>? lstChequePaperForPayingTypeMixed { get; set; }
    public List<ReportChequePaperForGetStorehouseReceiptWithIdDto>? lstStorehouseReceiptChequePaper { get; set; }
    public List<string> lstPropertySubPropertyNames { get; set; }
}

