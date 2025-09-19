namespace Accounting.Application.Services.SellFactorSection.Common;

public class RequestProductModelSellFactorOperationsDto
{
    public decimal? SellPrice { get; set; }
    public bool? HasTaxAndToll { get; set; }
    public decimal? Off { get; set; }
    public string OffTypeName { get; set; } = "";
    public decimal? OffOnCircular { get; set; }
    public string OffTypeOnCircularName { get; set; } = "";
    public long Count { get; set; }
}