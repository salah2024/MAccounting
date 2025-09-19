namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetAllProductModelStoreHouseReceipt;



public class ResultGetAllProductModelStoreHouseReceiptDto
{
    public string? CurrenctCurrency { get; set; }
    public string? AllPrice { get; set; }
    public string? AllPriceWithFactorOff { get; set; }
    public long AllCount { get; set; }
    public string FactoreCode { get; set; }
    public List<AllProductModelStoreHouseReceiptDto> lstAllProductModelStoreHouseReceipt { get; set; }
}

public class AllProductModelStoreHouseReceiptDto
{
    public Guid Id { get; set; }
    public string CategoryName { get; set; }
    public string ProductName { get; set; }
    public Guid ProductModelId { get; set; }
    public string ProductModelName { get; set; }
    public DateTime? ProductionDate { get; set; }
    public DateTime? ExpireDate { get; set; }
    public DateTime? EnterDate { get; set; }
    public decimal? BuyPrice { get; set; }
    public decimal? BuyPriceInBaseCurrency { get; set; }
    public decimal? CarryPrice { get; set; }
    public decimal? CarryPriceInBaseCurrency { get; set; }
    public decimal? Off { get; set; }
    public decimal? OffInBaseCurrency { get; set; }
    public string? OffTypeName { get; set; }
    public string? OffTypeBase { get; set; }
    public bool? HasTaxAndToll { get; set; }
    public decimal? TaxValue { get; set; }
    public decimal? TaxValueInBaseCurrency { get; set; }
    public decimal? TollValue { get; set; }
    public decimal? TollValueInBaseCurrency { get; set; }
    public string? TaxAndTollValueTypeName { get; set; }
    public string? BN { get; set; }
    public long AllCountRelateUnitBase { get; set; }
    public decimal? AllPrice { get; set; }
    public decimal? AllPriceInBaseCurrency { get; set; }
    public string AllPriceTitle { get; set; }
    public string? FinalPrice { get; set; }
    public string? FinalPriceInBaseCurrency { get; set; }
    public FinalPriceAndTaxAndTollValue finalPriceAndTaxAndTollValue { get; set; }
    public string StorehouseName { get; set; }
    public List<ProductModelStoreHouseReceiptValuesForGetAllPMSHRDto> lstProductModelStoreHouseReceiptValuesForGetAllPMSHR { get; set; }
    public List<SellPricesProductModelForGetAllPMSHRDto> lstSellPricesProductModelForGetAllPMSHR { get; set; }
    public List<ProductModelStoreHouseReceiptPropertySubPropertyForGetAllPMSHRDto> lstProductModelStoreHouseReceiptPropertySubPropertyForGetAllPMSHR { get; set; }
}