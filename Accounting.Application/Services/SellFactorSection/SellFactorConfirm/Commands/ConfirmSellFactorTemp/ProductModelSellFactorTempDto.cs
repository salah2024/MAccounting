namespace Accounting.Application.Services.SellFactorSection.SellFactorConfirm.Commands.ConfirmSellFactorTemp;

public class ProductModelSellFactorTempDto
{
    public Guid ProductModelStockId { get; set; }
    public long SellCount { get; set; }
    public decimal ProductModelPrice { get; set; }
}