namespace Accounting.Application.Services.SellFactorSection.SellFactor.Reports.ReportSellFactor;

public class ReportForGetAllPriceInsertedInSellFactorDto
{
    public decimal? SellPrice { get; set; }
    public bool? HasTaxAndToll { get; set; }
    public decimal? Off { get; set; }
    public string OffTypeName { get; set; }
    public long Count { get; set; }
}
