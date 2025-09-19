namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllProductModelFromProductModelStock;



public class GetAllProductModelPropertySubPropertyForSFDto
{
    public Guid PropertyId { get; set; }
    public string PropertyName { get; set; }
    public List<string> lstSubPropertyName { get; set; }
}