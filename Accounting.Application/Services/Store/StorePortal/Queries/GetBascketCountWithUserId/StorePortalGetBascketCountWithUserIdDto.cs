namespace Accounting.Application.Services.Store.StorePortal.Queries.GetBascketCountWithUserId;

public class StorePortalGetBascketCountWithUserIdDto
{
    public string Code { get; set; }
    public List<StorePortalBascketFavoriteStoreProductModelsForBasketCountDto> lstPM { get; set; }
}
