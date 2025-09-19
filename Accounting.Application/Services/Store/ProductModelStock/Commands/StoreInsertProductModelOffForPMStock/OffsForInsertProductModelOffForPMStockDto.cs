namespace Accounting.Application.Services.Store.ProductModelStock.Commands.StoreInsertProductModelOffForPMStock;

public class OffsForInsertProductModelOffForPMStockDto
{
    public decimal Value { get; set; }
    public decimal OffValue { get; set; }
    public Guid OffTypeId { get; set; }

}