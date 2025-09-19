namespace Accounting.Application.Services.SellFactorSection.SellFactorCircular.Queries.GetCurrentPMCircularInSellFactor;

public class RequestCurrentPMCircularInSellFactorDto
{
    public Guid ProductModelId { get; set; }
    public List<Guid>? lstPMPS { get; set; }
    public long? ProductModelCount { get; set; }
    public decimal? ProductModelPrice { get; set; }
}
