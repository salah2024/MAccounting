namespace Accounting.Application.Services.SellFactorSection.SellFactorCircular.Queries.CheckPMPrizeInPMStock;

public class RequestCheckPMPrizeInPMStock
{
    public Guid ProductModelId { get; set; }
    public List<Guid> lstPropertySubPropertyIds { get; set; }
    public Guid UnitId { get; set; }
    public long Count { get; set; }
}
