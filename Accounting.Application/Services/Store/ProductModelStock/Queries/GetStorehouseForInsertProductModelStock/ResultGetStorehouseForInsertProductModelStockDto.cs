namespace Accounting.Application.Services.Store.ProductModelStock.Queries.GetStorehouseForInsertProductModelStock;

public class ResultGetStorehouseForInsertProductModelStockDto
{
    public Guid StorehouseId { get; set; }
    public string StorehouseName { get; set; }
    public bool IsNode { get; set; }
}