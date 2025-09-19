namespace Accounting.Application.Services.Store.ProductModelStock.Commands.StoreInsertProductModelOffForPMStock;

public class GiftValuesForInsertProductModelOffForPMStockDto
{
    public decimal Value { get; set; }
    public Guid UnitId { get; set; }
    public Guid ProductModelId { get; set; }
}