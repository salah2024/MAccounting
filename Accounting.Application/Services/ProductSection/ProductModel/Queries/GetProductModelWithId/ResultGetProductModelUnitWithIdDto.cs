namespace Accounting.Application.Services.ProductSection.ProductModel.Queries.GetProductModelWithId;

public class ResultGetProductModelUnitWithIdDto
{
    public Guid UnitId { get; set; }
    public string UnitName { get; set; }
    public long Count { get; set; }
    public int Level { get; set; }
    public int? LevelNumRelativeToLevel { get; set; }
    public string RelativeToLevelName { get; set; }
    public bool? IsDefault { get; set; }
    public ResultGetProductModelUnitSizeWithIdDto? ProductModelUnitSize { get; set; }
}