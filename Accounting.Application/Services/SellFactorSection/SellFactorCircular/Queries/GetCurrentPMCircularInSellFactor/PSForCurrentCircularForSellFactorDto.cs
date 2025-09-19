namespace Accounting.Application.Services.SellFactorSection.SellFactorCircular.Queries.GetCurrentPMCircularInSellFactor;

public class PSForCurrentCircularForSellFactorDto
{
    public Guid PropertySubPropertyId { get; set; }
    public Guid PropertyId { get; set; }
    public Guid? SubPropertyId { get; set; }
    public string PropertyName { get; set; }
    public string SubPropertyName { get; set; }
}
