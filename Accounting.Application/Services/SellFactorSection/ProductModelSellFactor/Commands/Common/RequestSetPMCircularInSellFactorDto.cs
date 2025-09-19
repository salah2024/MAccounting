namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Commands.Common;

public class RequestSetPMCircularInSellFactorDto
{
    public Guid SellFactorId { get; set; }
    public Guid ProductModelStockId { get; set; }
    public long Count { get; set; }
    public decimal SellPrice { get; set; }
}
