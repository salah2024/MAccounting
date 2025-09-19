namespace Accounting.Application.Services.ProductSection.ProductModel.Commands.InsertNewProductModel;

public class ProductModelUnitDto
{
    public Guid UnitId { get; set; }
    public int Count { get; set; }
    public int Level { get; set; }
    public int? LevelNumRelativeToLevel { get; set; }
    public bool? IsDefault { get; set; }=false;
    public ProductModelUnitSizeDto ProductModelUnitSize { get; set; }  
}