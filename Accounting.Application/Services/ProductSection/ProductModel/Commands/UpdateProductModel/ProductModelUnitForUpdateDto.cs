namespace Accounting.Application.Services.ProductSection.ProductModel.Commands.UpdateProductModel;

public class ProductModelUnitForUpdateDto
{
    public Guid UnitId { get; set; }
    public int Count { get; set; }
    public int Level { get; set; }
    public int? LevelNumRelativeToLevel { get; set; }
    public bool? IsDefault { get; set; } = false;
    public ProductModelUnitSizeForUpdateDto ProductModelUnitSize { get; set; }  
}