namespace Accounting.Application.Services.ProductSection.ProductModel.Queries.GetAllProductModel;

public class ProductModelUnitsForGetAllProductModelDto
{
    public Guid Id { get; set; }
    public string UnitName { get; set; }
    public int Level { get; set; }
    public long Count { get; set; }
    public string? PrevLevelName { get; set; }
    public ProductModelUnitsForGetAllProductModelSizeDto? ProductModelUnitsSize { get; set; }
}