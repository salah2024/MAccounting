namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetProductModelSellFactorWithId;

public class ResultGetProductModelSellFactorWithIdDto
{
    public Guid CategoryId { get; set; }
    public Guid ProductModelStockId { get; set; }
    public long Count { get; set; }
    public decimal Off { get; set; }
    public Guid? OffTypeId { get; set; }
    public decimal VisitorPoorsant { get; set; }
    public Guid? VisitorPoorsantTypeId { get; set; }
    public decimal SellPrice { get; set; }
    public bool hasTaxAndToll { get; set; }
}