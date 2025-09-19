namespace Accounting.Application.Services.SellFactorSection.SellFactor.Commands.UpdateSellFactor;

public class AllProductModelSellFactorDto
{
    public decimal SellPrice { get; set; }
    public decimal FinalPrice { get; set; }
    public decimal Off { get; set; }
    public string OffTypeName { get; set; }
    public bool HasTaxAndToll { get; set; }
    public long AllCount { get; set; }
}