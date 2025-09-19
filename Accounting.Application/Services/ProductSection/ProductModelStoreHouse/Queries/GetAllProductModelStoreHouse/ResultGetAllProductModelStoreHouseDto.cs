namespace Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Queries.GetAllProductModelStoreHouse;

public class ResultGetAllProductModelStoreHouseDto
{
    public Guid Id { get; set; }
    public string StorehouseArrangementName { get; set; }
    public decimal? MaxValue { get; set; }
    public decimal? MinValue { get; set; }
    public decimal? OrderPointValue { get; set; }
    public string? UnitName { get; set; } 
}