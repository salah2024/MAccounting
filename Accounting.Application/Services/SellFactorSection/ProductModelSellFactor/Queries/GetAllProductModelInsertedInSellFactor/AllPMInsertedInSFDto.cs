namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllProductModelInsertedInSellFactor;

public class AllPMInsertedInSFDto
{
    public Guid Id { get; set; }
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; }
    public Guid ProductModelStockId { get; set; }
    public string ProductModelShowName { get; set; }
    public string StorehouseName { get; set; }
    public DateTime? ProductDate { get; set; }
    public DateTime? ExpireDate { get; set; }
    public long Count { get; set; }
    public bool HasTaxAndToll { get; set; }
    public decimal Off { get; set; }
    public decimal OffCalculated { get; set; }
    public string OffTypeName { get; set; }
    public decimal OffOnCircular { get; set; }
    public decimal OffInBaseCurrency { get; set; }
    public decimal OffCalculatedInBaseCurrency { get; set; }
    public string OffOnCircularTypeName { get; set; }
    public decimal VisitorPoorsant { get; set; }
    public decimal VisitorPoorsantInBaseCurrency { get; set; }
    public string VisitorPoorsantTypeName { get; set; }
    public decimal SellPrice { get; set; }
    public decimal SellPriceInBaseCurrency { get; set; }
    public decimal? FinalPrice { get; set; }
    public decimal? FinalPriceInBaseCurrency { get; set; }
    public decimal? TaxAndTollValue { get; set; }
    public decimal TaxAndTollCalculated { get; set; }
    public decimal TaxAndTollCalculatedBaseCurrency { get; set; }
    public List<GetAllPMInsertedInSFPSIdsForSFDto> lstPropertySubPropertyIds { get; set; }
    public List<GetAllPMInsertedInSFPSStringForSFDto> lstPropertySubPropertyNames { get; set; }
}
