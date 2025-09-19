namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptWithId;

public class PayingTypeMixedStorehouseReceiptDocsForGetSHRWithIdDto
{
    public string DocName { get; set; }
    public decimal DocNum { get; set; }
    public DateTime DocDate { get; set; }
    public string Description { get; set; }
    public Guid DocTypeId { get; set; }
}
