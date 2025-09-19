namespace Accounting.Application.Services.Store.ProductModelOff.Queries.StoreGetUnitForProductModelOff;

public class ResultUnitsForInsertProductModelOffDto
{
    public Guid UnitId { get; set; }
    public string UnitName { get; set; }
    public int Level { get; set; }
    public long NumIncludedFromPreviousLevel { get; set; }
}