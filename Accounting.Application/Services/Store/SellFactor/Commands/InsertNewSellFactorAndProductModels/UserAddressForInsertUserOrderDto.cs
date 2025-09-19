namespace Accounting.Application.Services.Store.SellFactor.Commands.InsertNewSellFactorAndProductModels;

public class UserAddressForInsertUserOrderDto
{
    public Guid? PrCi { get; set; }
    public Guid? AreaId { get; set; }
    public Guid? RouteId { get; set; }
    public string PrCiName { get; set; }
    public string Area { get; set; }
    public string Route { get; set; }
    public string Address { get; set; }
    public string PostalCode { get; set; }
    public string TelePhone { get; set; }
}