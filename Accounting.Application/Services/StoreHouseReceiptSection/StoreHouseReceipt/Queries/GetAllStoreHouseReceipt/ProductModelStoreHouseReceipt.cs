namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllStoreHouseReceipt;

public class ProductModelStoreHouseReceipt
{
    public Guid ProductModelId { get; set; }
    public bool HasTaxAndToll { get; set; }
    public decimal Off { get; set; }
    public Guid OffTypeId { get; set; }
    public decimal BuyPrice { get; set; }
}