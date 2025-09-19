namespace Accounting.Application.Services.StoreHouseReceiptSection.SellPricesProductModelReceipt.Forms;

public class InsertNewSellPricesProductModelReceiptFrm
{
    public Guid ProductModelStoreHouseReceiptId { get; set; }
    public Guid RangesSellPriceId { get; set; }
    //public Guid ProductModelId { get; set; }
    //public Guid StorehouseId { get; set; }
    //public DateTime ProductDate { get; set; }
    //public DateTime ExpireDate { get; set; }
    //public List<Guid> lstPropertySubProperties { get; set; }
    public decimal Price { get; set; }
    public Guid CurrencyTypeId { get; set; }
    public Guid? CountryProvinceCityId { get; set; }
    public Guid? AreaId { get; set; }
    public Guid? RouteId { get; set; }
}