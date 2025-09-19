namespace Accounting.Application.Services.Store.SellFactor.Forms;

public class StoreInsertNewSellFactorAndProductModelsFrm
{
    public Guid BasketFavoriteId { get; set; }
    public Guid BuyerId { get; set; }
    public Guid UserId { get; set; }
    public Guid AddressId { get; set; }
    public string AddressType { get; set; }
    public List<RequestForProductModelForStoreSaveOrderDto> lstPMFSSOrder { get; set; }
}

public class RequestForProductModelForStoreSaveOrderDto
{
    public Guid ProductModelStockId { get; set; }
    public long Count { get; set; }
}

public class ProductModelForStoreSaveOrderDto
{
    public Guid ProductModelId { get; set; }
    public Guid ProductModelStockId { get; set; }
    public long Count { get; set; }
    public List<Guid> lstPropertySubPropertyIdsForPMSFIds { get; set; }
    public DateTime? ExpireDate { get; set; }
    public DateTime? ProductDate { get; set; }
    public string AdditionalCode { get; set; }
}
//public class PropertySubPropertyIdsForStoreSaveOrderDto
//{
//    public Guid PropertyId { get; set; }
//    public Guid SubPropertyId { get; set; }
//}
public class RequestCountProductForStoreSaveOrderDto
{
    public Guid UnitId { get; set; }
    public long Count { get; set; }
}