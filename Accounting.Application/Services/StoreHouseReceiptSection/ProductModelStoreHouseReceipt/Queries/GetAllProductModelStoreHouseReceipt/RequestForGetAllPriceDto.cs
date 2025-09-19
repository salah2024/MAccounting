namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetAllProductModelStoreHouseReceipt;



public class RequestForGetAllPriceDto
{
    public decimal? BuyPrice { get; set; }
    public bool? HasTaxAndToll { get; set; }
    public decimal? CarryPrice { get; set; }
    public decimal? Off { get; set; }
    public string OffTypeName { get; set; }
    public decimal? AllCountRelateUnitBase { get; set; }
    public decimal? TaxValue { get; set; }
    public decimal? TollValue { get; set; }
    public string? TaxAndTollValueTypeName { get; set; }
    public bool blnIsDoneCurrencyRound { get; set; }
}