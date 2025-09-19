namespace Accounting.Application.Services.Store.BascketFavorite.Queries.GetProductModelInBascketWithUserId;

public class ProductModelInBasketPropertySubPropertyDto
{
    public Guid PropertyId { get; set; }
    public string PropertyName { get; set; }
    public List<string> lstSubPropertyName { get; set; }
}