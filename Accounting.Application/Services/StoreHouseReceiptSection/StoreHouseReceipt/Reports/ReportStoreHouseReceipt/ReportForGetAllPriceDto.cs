namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Reports.ReportStoreHouseReceipt;

public class ReportForGetAllPriceDto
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
}

