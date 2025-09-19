namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllProductModelFromProductModelStock;



public class ProductModelForProductModelStockDto
{
    public Guid ProductModelStockId { get; set; }
    public Guid CategoryId { get; set; }
    public Guid? BrandId { get; set; }
    public Guid ProductModelId { get; set; }
    public string BrandFileName { get; set; }
    public string BrandFilePath { get; set; }
    public string BrandName { get; set; }
    public string AdditionalCode { get; set; }
    public string ProductModelShowName { get; set; }
    public string FilePath { get; set; }
    public string FileName { get; set; }
    public string ProductName { get; set; }
    public string ProductDescription { get; set; }
    public string ProductModelName { get; set; }
    public string ProductModelDescription { get; set; }
    public long StockCount { get; set; }
    public long StockCountInOpenFactor { get; set; }
    public decimal ProductModelPrice { get; set; }
    public decimal dStoreSellPrice { get; set; }
    public decimal dStoreSellPriceInBaseCurrency { get; set; }
    public DateTime? ProductDate { get; set; }
    public DateTime? ExpireDate { get; set; }
    public string StorehouseName { get; set; }
    public Guid StorehouseId { get; set; }
    public List<string> lstBarcode { get; set; }
    public List<Guid> lstPropertySubPropertyOnlyIds { get; set; }
    public List<GetAllProductModelPropertySubPropertyIdsForSFDto> lstPropertySubPropertyIds { get; set; }
    public List<GetAllProductModelPropertySubPropertyStringForSFDto> lstPropertySubPropertyNames { get; set; }
}