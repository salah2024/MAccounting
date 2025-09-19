namespace Accounting.Application.Services.Store.BascketFavorite.Commands.InsertNewUserBascket;

public class UnitForPMAddToBasketDto
{
    public Guid UnitId { get; set; }
    public string UnitName { get; set; }
    public long Count { get; set; }
    public int Level { get; set; }
}