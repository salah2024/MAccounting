namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptWithDetails;

public class PayingTypeMixedStorehouseReceiptDocsForGetSHRWithDetailsDto
{
    public string DocName { get; set; }
    public decimal DocNum { get; set; }
    public DateTime DocDate { get; set; }
    public string Description { get; set; }
    public Guid MediaId { get; set; }
    public string MediaTypeName { get; set; }
    public string FileName { get; set; }
    public string FilePath { get; set; }
}