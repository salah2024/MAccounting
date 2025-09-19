namespace Accounting.Application.Services.Store.ProductModel.Queries.GetProductModelWithAdditionalCode;

public class ProductModelUnitForStoreProductDetailsDto
{
    public Guid UnitId { get; set; }
    public string UnitName { get; set; }
    public string UnitBaseName { get; set; }
    public long Count { get; set; }
    public int Level { get; set; }
    public int? LevelNumRelativeToLevel { get; set; }
}