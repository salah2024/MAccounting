namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Queries.GetAllPMInStoreHouseReceiptReturn;

public class ResultGetAllPMInStoreHouseReceiptReturnDto
{
    public string ProductModelShowName { get; set; }
    public Guid ProductModelStoreHouseReceiptId { get; set; }
    public long AllCount { get; set; }
    public long ReturnCount { get; set; }
    public long RemainCount { get; set; }
    public DateTime InsertDateTime { get; set; }
    public DateTime? ProductDate { get; set; }
    public DateTime? ExpireDate { get; set; }
}
