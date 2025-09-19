namespace Accounting.Application.Services.StoreHouseReceiptSection.SellPricesProductModelReceipt.Forms;

public class SellPricesProductModelReceiptFrm
{
    public Guid SellPricesProductModelReceiptId { get; set; }
    public Guid RangesSellPriceId { get; set; }
    public decimal Price { get; set; }
    public Guid CurrencyTypeId { get; set; }
    public Guid? CountryProvinceCityId { get; set; }
    public Guid? AreaId { get; set; }
    public Guid? RouteId { get; set; }
}