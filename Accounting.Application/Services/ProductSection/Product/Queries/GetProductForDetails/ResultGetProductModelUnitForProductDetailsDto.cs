namespace Accounting.Application.Services.ProductSection.Product.Queries.GetProductForDetails;
//public class ResultGetProductModelSizeForProductDetailsDto
//{
//    public decimal Length { get; set; }
//    public decimal Width { get; set; }
//    public decimal Height { get; set; }
//    public decimal Weight { get; set; }
//    public decimal Volume { get; set; }
//}

public class ResultGetProductModelUnitForProductDetailsDto
{
    public string UnitName { get; set; }
    public long Count { get; set; }
    public int Level { get; set; }
    public int? CountRelativeToLevel { get; set; }
    public string CountRelativeToLevelName { get; set; }
    public ResultGetProductModelUnitSizeForProductDetailsDto ProductModelUnitSize { get; set; }
}