namespace Accounting.Application.Services.ProductSection.ProductModel.Queries.GetProductModelForDetails;

public class ResultGetProductModelUnitForDetailsDto
{
    public string UnitName { get; set; }
    public long Count { get; set; }
    public int Level { get; set; }
    public int? CountRelativeToLevel { get; set; }
    public string CountRelativeToLevelName { get; set; }
    public ResultGetProductModelUnitSizeForDetailsDto ProductModelUnitSize { get; set; }
}