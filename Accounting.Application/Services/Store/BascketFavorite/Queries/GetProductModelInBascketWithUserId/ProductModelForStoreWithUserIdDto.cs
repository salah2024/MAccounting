namespace Accounting.Application.Services.Store.BascketFavorite.Queries.GetProductModelInBascketWithUserId;

public class ProductModelForStoreWithUserIdDto
{
    public string ProductName { get; set; }
    public string ProductModelName { get; set; }
    public string BrandName { get; set; }
    public string ProductModelShowName { get; set; }
    public string ProductDescription { get; set; }
    public string ProductModelDescription { get; set; }
    public string CategoryName { get; set; }
    public List<CategoriesForBascketWithUserIdDto> Categories { get; set; }
    public Guid BrandMediaId { get; set; }
    public Guid ProductModelMediaId { get; set; }
    public string MediaTypeName { get; set; }
    public string FilePath { get; set; }
    public string FileName { get; set; }
    public Guid ProductModelStockId { get; set; }
    public Guid ProductModelId { get; set; }
    //public Decimal Off { get; set; }
    public long Count { get; set; }
    public long StockCount { get; set; }
    public List<Guid> lstPropertySubPropertyIdsForPMSFIds { get; set; }
    public List<ProductModelInBasketPropertySubPropertyIdsDto>? lstPMPSIds { get; set; }
    public List<ProductModelInBasketPropertySubPropertyStringDto>? lstPMPS { get; set; }
    public List<ProductModelUnitForPMInBascketWithUserId> lstProductModelUnitForStoreProductDetails { get; set; }
    public OffProductModelStockForBascketWithUserIdDto Off { get; set; }
    public DateTime? ExpireDate { get; set; }
    public DateTime? ProductDate { get; set; }
    public string AdditionalCode { get; set; }
    public decimal dStoreSellPrice { get; set; }
    //public string StoreSellPrice { get; set; }
    public decimal FinalPrice { get; set; }
}

public class CategoriesForBascketWithUserIdDto
{
    public Guid? CategoryId { get; set; }
    public string CategoryName { get; set; }
}