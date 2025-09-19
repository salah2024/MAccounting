namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllStoreHouseReceipt;

public class ProductModelStoreHouseReceiptDto
{
    public Guid ProductModelId { get;set; }
    public decimal? BuyPrice { get; set; }
    public decimal? BuyPriceInCurrencyBase { get; set; }
    public decimal? CarryPrice { get; set; }
    public decimal? CarryPriceInCurrencyBase { get; set; }
    public decimal? Off { get; set; }
    public decimal? OffInCurrencyBase { get; set; }
    public string? OffTypeName { get; set; }
    public bool? HasTaxAndToll { get; set; }
    public decimal? TaxValue { get; set; }
    public decimal? TaxValueInCurrencyBase { get; set; }
    public decimal? TollValue{ get; set; }
    public decimal? TollValueInCurrencyBase { get; set; }
    public string? TaxAndTollValueType { get; set; }
    public long AllCountRelateUnitBase { get; set; }
}