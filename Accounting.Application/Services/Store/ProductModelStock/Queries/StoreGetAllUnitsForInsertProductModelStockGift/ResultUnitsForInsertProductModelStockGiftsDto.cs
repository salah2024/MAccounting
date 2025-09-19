namespace Accounting.Application.Services.Store.ProductModelStock.Queries.StoreGetAllUnitsForInsertProductModelStockGift;



public class ResultUnitsForInsertProductModelStockGiftsDto
{
    public Guid UnitId { get; set; }
    public string UnitName { get; set; }
    public int Level { get; set; }
    public long NumIncludedFromPreviousLevel { get; set; }
}