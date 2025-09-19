namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Reports.ReportStoreHouseReceipt;

public class ReportPayingTypeMixedStorehouseReceiptDocsForGetSHRWithIdDto
{
    public string DocName { get; set; }
    public decimal DocNum { get; set; }
    public DateTime DocDate { get; set; }
    public string Description { get; set; }
    public Guid DocTypeId { get; set; }
}

