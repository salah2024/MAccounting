namespace Accounting.Application.Services.Store.ProductModel.Queries.GetProductModelWithAdditionalCode;

public class ProductModelStockForStoreProductDetailsDto
{
    public long StockCount { get; set; }
    public decimal ProductModelPrice { get; set; }
    public DateTime? ProductDate { get; set; }
    public DateTime? ExpireDate { get; set; }
    public Guid StorehouseId { get; set; }
    //public string StoreSellPrice { get; set; }
    public List<Guid>? lstPMPSOnlyIds { get; set; }
    public List<ProductModelWithAdditionalCodePropertySubPropertyIdsDto> lstPropertySubPropertyIds { get; set; }
    public List<ProductModelWithAdditionalCodePropertySubPropertyStringDto> lstPropertySubPropertyNames { get; set; }
}