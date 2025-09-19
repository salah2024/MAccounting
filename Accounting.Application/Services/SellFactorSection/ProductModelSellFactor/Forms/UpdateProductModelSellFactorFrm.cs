namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Forms;

public class UpdateProductModelSellFactorFrm
{
    public Guid ProductModelSellFactorId { get; set; }
    public Guid ProductModelStockId { get; set; }
    public Decimal Off { get; set; }
    public Guid OffTypeId { get; set; }
    public decimal SellPrice { get; set; }
    public decimal VisitorPoorsant { get; set; }
    public Guid VisitorPoorsantTypeId { get; set; }
    public long Count { get; set; }
    public bool HasTaxAndToll { get; set; }
    public Guid OtherCurrencyId { get; set; }
}