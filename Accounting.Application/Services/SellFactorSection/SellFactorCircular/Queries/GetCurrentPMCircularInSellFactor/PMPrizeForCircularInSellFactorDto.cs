namespace Accounting.Application.Services.SellFactorSection.SellFactorCircular.Queries.GetCurrentPMCircularInSellFactor;

public class PMPrizeForCircularInSellFactorDto
{
    public Guid ProductModelId { get; set; }
    public string ProductName { get; set; }
    public Guid UnitId { get; set; }
    public string UnitName { get; set; }
    public int Count { get; set; }
    public List<PSForCurrentCircularForSellFactorDto> lstCircularStepPrizePropertySubProperties { get; set; }
}
