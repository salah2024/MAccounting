using Accounting.Application.Services.Store.ProductModel.Queries.GetAllProductModel;

namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllProductModelFromProductModelStock;



public class ResultStoreGetAllProductModelFromProductModelStockDto
{
    public Guid ProductModelId { get; set; }
    public string ProductName { get; set; }
    public string ProductDescription { get; set; }
    public string ProductModelName { get; set; }
    public string ProductModelDescription { get; set; }
    public string StorehouseAddress { get; set; }
    public long BuyCount { get; set; }
    public long SellCount { get; set; }
    public long StockCount { get; set; }
    public decimal ProductModelPrice { get; set; }
    public DateTime? ProductDate { get; set; }
    public DateTime? ExpireDate { get; set; }
    public Guid StorehouseId { get; set; }
    public string StorehouseName { get; set; }
    public List<Guid> lstPropertySubPropertyIds { get; set; }
    public List<ProductModelStockPropertySubPropertyForStoreDto> lstPropertySubPropertyNames { get; set; }
}