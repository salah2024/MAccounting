namespace Accounting.Application.Services.Store.SellFactor.Commands.InsertNewSellFactorAndProductModels;

public class RequestProductModelForStoreSaveOrderDto
{
    public Guid ProductModelId { get; set; }
    public DateTime ProductDate { get; set; }
    public DateTime ExpireDate { get; set; }
    public List<Guid> PropertySubPropertyIds { get; set; }
}