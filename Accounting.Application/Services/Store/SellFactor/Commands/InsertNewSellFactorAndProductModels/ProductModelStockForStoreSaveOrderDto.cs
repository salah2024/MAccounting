namespace Accounting.Application.Services.Store.SellFactor.Commands.InsertNewSellFactorAndProductModels;

public class ProductModelStockForStoreSaveOrderDto
{
    public string ProductModelName { get; set; }
    public Guid ProductModelId { get; set; }
    public Guid StorehouseId { get; set; }
    public long StockCount { get; set; }
    public decimal StoreSellPrice { get; set; }
    public List<Guid> lstPMSPSIds { get; set; }
    public DateTime? ProductDate { get; set; }
    public DateTime? ExpireDate { get; set; }
}