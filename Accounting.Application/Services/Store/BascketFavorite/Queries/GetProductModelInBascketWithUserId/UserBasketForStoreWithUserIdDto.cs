namespace Accounting.Application.Services.Store.BascketFavorite.Queries.GetProductModelInBascketWithUserId;

public class UserBasketForStoreWithUserIdDto
{
    public string Code { get; set; }
    public decimal AllPrice { get; set; }
    public List<ProductModelForStoreWithUserIdDto> lstPM { get; set; }
}