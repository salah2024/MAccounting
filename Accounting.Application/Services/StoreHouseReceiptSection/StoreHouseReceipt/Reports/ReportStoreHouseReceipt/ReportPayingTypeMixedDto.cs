namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Reports.ReportStoreHouseReceipt;

public class ReportPayingTypeMixedDto
{
    public decimal ValuePrice { get; set; }
    public Guid StoreHouseReceiptPayingTypeMixedId { get; set; }
    public string PayingTypeName { get; set; }
    public string PayingTypeBase { get; set; }
    /// <summary>
    /// شماره پیگیری رسید
    /// </summary>
    public string? NumOfDoc { get; set; }
    public List<ReportPayingTypeMixedStorehouseReceiptDocsForGetSHRWithIdDto> lstSHRDocs { get; set; }
    public List<ReportAccountingHeadForStoreHouseReceiptDto>? lstAHSHRPM { get; set; }
    public List<ReportInsertPayingTypeMixedChequePaperForGetSHRDto>? lstPayingTypeMixChequePaper { get; set; }
}

