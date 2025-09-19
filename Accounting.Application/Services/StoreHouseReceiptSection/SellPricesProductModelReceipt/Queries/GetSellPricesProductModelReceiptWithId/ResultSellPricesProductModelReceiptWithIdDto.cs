namespace Accounting.Application.Services.StoreHouseReceiptSection.SellPricesProductModelReceipt.Queries.GetSellPricesProductModelReceiptWithId;



public class ResultSellPricesProductModelReceiptWithIdDto
{
    public Guid PMSRId { get; set; }
    public Guid RangesSellPriceId { get; set; }
    public string RangesSellPriceName { get; set; }
    public decimal Price { get; set; }
    public Guid CurrencyTypeId { get; set; }
    public Guid? CountryProvinceCityId { get; set; }
    public Guid? AreaId { get; set; }
    public Guid? RouteId { get; set; }
    public Guid? ParentId { get; set; }
    public string? ParentName { get; set; }
}