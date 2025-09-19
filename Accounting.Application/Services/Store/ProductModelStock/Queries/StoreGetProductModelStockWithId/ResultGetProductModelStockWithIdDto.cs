namespace Accounting.Application.Services.Store.ProductModelStock.Queries.StoreGetProductModelStockWithId;

public class ResultGetProductModelStockWithIdDto
{
    public string CategoryName { get; set; }
    public string ProductName { get; set; }
    public  string ProductModelName { get; set; }
    public Guid ProductModelId { get; set; }
    public Guid StorehouseId { get; set; }
    public DateTime? ProductDate { get; set; }
    public DateTime? ExpireDate { get; set; }
    public decimal SellPrice { get; set; }
    public long StockCount { get; set; }
    public List<Guid> lstPropertySubProperty { get; set; }
}