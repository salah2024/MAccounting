namespace Accounting.Application.Services.Store.BascketFavorite.Queries.GetProductModelInBascketWithUserId;

public class OffProductModelStockForBascketWithUserIdDto
{
    public List<PMOffForBascketWithUserIdDto> lstOffs { get; set; }
    public List<ProductModelGiftForBascketWithUserIdDto> lstGifts { get; set; }
    public string UnitName { get; set; }
    public string UnitBaseName { get; set; }
}