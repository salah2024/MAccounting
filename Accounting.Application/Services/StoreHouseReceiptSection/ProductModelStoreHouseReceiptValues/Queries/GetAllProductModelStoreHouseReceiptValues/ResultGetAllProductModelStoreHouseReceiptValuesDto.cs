namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Queries.GetAllProductModelStoreHouseReceiptValues;

public class ResultGetAllProductModelStoreHouseReceiptValuesDto
{
    public Guid Id { get; set; }
    //public Guid StorehouseId { get; set; }
    public Guid ProductUnitId { get; set; }
    public string ProductUnitName { get; set; }
    public long Count { get; set; }
    //public string StorehouseName { get; set; }
    public long CountRelateUnitBase { get; set; }
}
