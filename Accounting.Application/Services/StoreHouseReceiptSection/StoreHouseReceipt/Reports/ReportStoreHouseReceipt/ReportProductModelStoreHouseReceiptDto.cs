using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetAllProductModelStoreHouseReceipt;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Reports.ReportStoreHouseReceipt;

public class ReportProductModelStoreHouseReceiptDto
{
    public Guid Id { get; set; }
    public string CategoryName { get; set; }
    public string ProductName { get; set; }
    public string ProductModelName { get; set; }
    public string ProductModelNameShow { get; set; }
    public string? ProductionDate { get; set; }
    public string? ExpireDate { get; set; }
    public string? EnterDate { get; set; }
    public decimal? BuyPrice { get; set; }
    public decimal? CarryPrice { get; set; }
    public decimal? Off { get; set; }
    public string? OffTypeName { get; set; }
    public string? OffTypeNameShow { get; set; }
    public bool? HasTaxAndToll { get; set; }
    //public string HasTaxAndTollShow { get; set; }
    public decimal? TaxValue { get; set; }
    public decimal? TollValue { get; set; }
    public string? TaxAndTollValueTypeName { get; set; }
    public string? BN { get; set; }
    public long Count { get; set; }
    public long AllCountRelateUnitBase { get; set; }
    public decimal? AllPrice { get; set; }
    public string AllPriceTitle { get; set; }
    public decimal? FinalPrice { get; set; }
    public string TaxAndTollTitle { get; set; }
    //public string? TaxAndTollTypeName { get; set; }
    public string StorehouseName { get; set; }
    public List<ReportProductModelStoreHouseReceiptValuesForGetAllPMSHRDto> lstProductModelStoreHouseReceiptValuesForGetAllPMSHR { get; set; }
    public List<SellPricesProductModelForGetAllPMSHRDto> lstSellPricesProductModelForGetAllPMSHR { get; set; }
    public List<ReportGetAllProductModelPropertySubPropertyIdsForSFDto> lstPropertySubPropertyIds { get; set; }
    public string lstPropertySubPropertyNames { get; set; }
}

