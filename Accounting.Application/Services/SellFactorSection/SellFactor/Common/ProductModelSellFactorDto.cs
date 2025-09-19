namespace Accounting.Application.Services.SellFactorSection.SellFactor.Common;

public class ProductModelSellFactorDto
{
    public decimal SellPrice { get; set; }
    public decimal? Off { get; set; }
    public string? OffTypeName { get; set; }
    public decimal? OffOnCircular { get; set; }
    public string? OffTypeOnCircularName { get; set; }
    public decimal? VisitorPoorsant { get; set; }
    public string? VisitorPoorsantTypeName { get; set; }
    public bool? HasTaxAndToll { get; set; }
    public long Count { get; set; }
}