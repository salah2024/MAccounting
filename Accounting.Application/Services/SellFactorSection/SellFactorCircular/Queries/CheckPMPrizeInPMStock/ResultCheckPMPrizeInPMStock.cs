namespace Accounting.Application.Services.SellFactorSection.SellFactorCircular.Queries.CheckPMPrizeInPMStock;

public class ResultCheckPMPrizeInPMStock
{
    public Guid Id { get; set; }
    public Guid ProductModelId { get; set; }
    public string ProductModelName { get; set; }
    public long CountInStock { get; set; }
    public DateTime? ProductDate { get; set; }
    public DateTime? ExpireDate { get; set; }
    public List<Guid> lstPropertySubProperties { get; set; }
}
