namespace Accounting.Application.Services.Store.ProductModelStock.Queries.StoreGetUnitForInsertProductModelStockOff;

public class ResultUnitsForInsertProductModelStockOffDto
{
    public Guid UnitId { get; set; }
    public string UnitName { get; set; }
    public int Level { get; set; }
    public long NumIncludedFromPreviousLevel { get; set; }
}