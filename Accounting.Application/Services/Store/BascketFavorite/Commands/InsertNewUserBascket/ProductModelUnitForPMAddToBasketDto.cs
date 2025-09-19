namespace Accounting.Application.Services.Store.BascketFavorite.Commands.InsertNewUserBascket;

public class ProductModelUnitForPMAddToBasketDto
{
    public Guid ProductModelId { get; set; }
    public List<UnitForPMAddToBasketDto> lstProductModelUnits { get; set; }
}