namespace Accounting.Application.Services.SellFactorSection.SellFactorCircular.Commands.InsertPMStockInPMStockGift;

public class RequestInsertPMStockInPMStockGiftDto
{
    public Guid SellFactorId { get; set; }
    public Guid ProductModelStockId { get; set; }
    public Guid? ParentProductModelStockId { get; set; }
    public long Count { get; set; }
}
