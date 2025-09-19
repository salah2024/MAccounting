namespace Accounting.Application.Services.Store.BascketFavorite.Queries.GetProductModelInBascketWithUserId;

public class ProductModelUnitForPMInBascketWithUserId
{
    public Guid Id { get; set; }
    public bool IsActive { get; set; }
    public Guid UnitId { get; set; }
    public string UnitName { get; set; }
    public string UnitBaseName { get; set; }
    public long Count { get; set; }
    public int Level { get; set; }
    public int? LevelNumRelativeToLevel { get; set; }
}