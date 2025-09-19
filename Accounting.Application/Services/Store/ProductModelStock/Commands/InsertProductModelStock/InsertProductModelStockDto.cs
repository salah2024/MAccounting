namespace Accounting.Application.Services.Store.ProductModelStock.Commands.InsertProductModelStock;

public class InsertProductModelStockDto
{
    public Guid ProductModelId { get; set; }
    public Guid StorehouseId { get; set; }
    public DateTime? ProductDate { get; set; }
    public DateTime? ExpireDate { get; set; }
    public decimal SellPrice { get; set; }
    public List<UnitValueProductModelStockDto> lstUnitValues { get; set; }
    public List<Guid> lstPropertySubProperties { get; set; }
}