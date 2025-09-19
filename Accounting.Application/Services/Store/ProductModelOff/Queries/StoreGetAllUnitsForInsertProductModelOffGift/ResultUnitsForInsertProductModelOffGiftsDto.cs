namespace Accounting.Application.Services.Store.ProductModelOff.Queries.StoreGetAllUnitsForInsertProductModelOffGift;

public class ResultUnitsForInsertProductModelOffGiftsDto
{
    public Guid UnitId { get; set; }
    public string UnitName { get; set; }
    public int Level { get; set; }
    public long NumIncludedFromPreviousLevel { get; set; }
}