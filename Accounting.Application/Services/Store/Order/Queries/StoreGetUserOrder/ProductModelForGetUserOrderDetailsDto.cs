namespace Accounting.Application.Services.Store.Order.Queries.StoreGetUserOrder;

public class ProductModelForGetUserOrderDetailsDto
{
    public string Barcode { get; set; }
    public string AdditionalCode { get; set; }
    public Guid CategoryId { get; set; }
    public string AllCategoryName { get; set; }
    //public string Code { get; set; }
    //public Guid ProductId { get; set; }
    public Guid? ProductModelMediaId { get; set; }
    public string ProductName { get; set; }
    public string ProductModelName { get; set; }
    public string ProductModelShowName { get; set; }
    //public string FilePath { get; set; }
    //public string FileName { get; set; }
    public decimal Off { get; set; }
    public string OffTypeName { get; set; }
    public long Count { get; set; }
    public decimal dSellPrice { get; set; }
    public string AllSellPrice { get; set; }
    public string SellPrice { get; set; }
    public DateTime? ProductionDate { get; set; }
    public DateTime? ExpireDate { get; set; }
    //public List<OffProductModelStockForGetUserOrderDetailsDto> Off { get; set; }
    public List<StoreGetUserOrderProductModelPropertySubPropertyStringDto> lstPropertySubPropertyNames { get; set; }
    public List<ProductModelUnitForGetUserOrderDetailsDto> lstProductModelUnitForStoreProductDetails { get; set; }
}

public class OffProductModelStockForGetUserOrderDetailsDto
{
    public decimal OffValue { get; set; }
    public string OffTypeName { get; set; }
    public string UnitName { get; set; }
}
public class ProductModelUnitForGetUserOrderDetailsDto
{
    public Guid UnitId { get; set; }
    public string UnitName { get; set; }
    public long Count { get; set; }
    public int Level { get; set; }
    public int? LevelNumRelativeToLevel { get; set; }
}