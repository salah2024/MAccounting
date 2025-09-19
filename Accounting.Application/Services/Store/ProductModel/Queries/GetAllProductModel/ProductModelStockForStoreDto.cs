using Accounting.Application.Services.Store.Common;

namespace Accounting.Application.Services.Store.ProductModel.Queries.GetAllProductModel;

public class ProductModelForStoreDto
{
    public Guid Id { get; set; }    
    public Guid CategoryId { get; set; }
    public List<Guid> AllCategoryIds { get; set; }
    public List<Guid> AllGuildIds { get; set; }
    public string CategoryName { get; set; }
    public List<CategoriesForOrderListingDto> Categories { get; set; }
    public Guid? BrandId { get; set; }
    public string BrandFileName { get; set; }
    public string BrandFilePath { get; set; }
    public Guid BrandMediaId { get; set; }
    public string BrandName { get; set; }
    public string AdditionalCode { get; set; }
    public Guid ProductId { get; set; }
    public Guid ProductModelId { get; set; }
    public Guid ProductModelMediaId { get; set; }
    public List<Guid> lstGuilds { get; set; }
    public string ProductName { get; set; }
    public List<ProductModelTranslateForStoreDto> lstTranslateShowName { get; set; }
    public string ProductDescription { get; set; }
    public string ProductModelName { get; set; }
    public string ProductModelDescription { get; set; }
    public string ProductModelShowName { get; set; }
    public string FilePath { get; set; }
    public string FileName { get; set; }
    public DateTime? ProductDate { get; set; }
    public DateTime? ExpireDate { get; set; }
    public Guid StorehouseId { get; set; }
    public long StockCount { get; set; }
    public decimal dStoreSellPrice { get; set; }
    public bool IsInBasket { get; set; }
    public long CountInBasket { get; set; }
    public string MediaTypeName { get; set; }
    public OffProductModelStockForStoreDto? Off { get; set; }
    //public long BuyCount { get; set; }
    //public long SellCount { get; set; }
    //public decimal Off { get; set; }
    public List<GetAllProductModelPropertySubPropertyIdsDto> lstPropertySubPropertyIds { get; set; }
    public List<GetAllProductModelPropertySubPropertyStringDto> lstPropertySubPropertyNames { get; set; }
    public List<ProductModelStockForStoreDto>? lstProductModelStockForStore { get; set; }
    public List<ProductModelUnitForStoreGetAllProductModelDto> lstProductModelUnitForStoreGetAllProductModels { get; set; }
}

public class CategoriesForOrderListingDto
{
    public Guid? CategoryId { get; set; }
    public string CategoryName { get; set; }
}

public class ProductModelUnitForStoreGetAllProductModelDto
{
    public Guid UnitId { get; set; }
    public string UnitName { get; set; }
    public string UnitBaseName { get; set; }
    public long Count { get; set; }
    public int Level { get; set; }
    public int? LevelNumRelativeToLevel { get; set; }
}

public class ProductModelTranslateForStoreDto
{
    public string ProductModelTranslate { get; set; }
    public string ProductTranslate { get; set; }
}

public class ProductModelStockForStoreDto
{
    public Guid ProductModelStockId { get; set; }
    public Guid ProductModelId { get; set; }
    public bool IsInBasket { get; set; }
    public long CountInBasket { get; set; }
    public long StockCount { get; set; }
    public decimal ProductModelPrice { get; set; }
    public decimal dStoreSellPrice { get; set; }
    public DateTime? ProductDate { get; set; }
    public DateTime? ExpireDate { get; set; }
    public Guid StorehouseId { get; set; }
    //public string StoreSellPrice { get; set; }
    public List<Guid>? lstPMPSOnlyIds { get; set; }
    public List<GetAllProductModelPropertySubPropertyIdsDto>? lstPropertySubPropertyIds { get; set; }
    public List<GetAllProductModelPropertySubPropertyStringDto>? lstPropertySubPropertyNames { get; set; }
}
public class OffProductModelStockForStoreDto
{
    public Guid ProductModelId { get; set; }
    public List<OffsForStoreGetAllProductModelDto>? lstOffs { get; set; }
    public List<GiftsForStoreGetAllProductModelDto>? lstGifts { get; set; }
    public string UnitName { get; set; }
    public string UnitBaseName { get; set; }
}

public class GiftsForStoreGetAllProductModelDto
{
    /// <summary>
    /// به ازای هر واحد واحدهای جایزه داده شده در جدول 
    /// GiftValues
    /// </summary>
    public decimal Value { get; set; }
    public List<GiftValuesForStoreGetAllProductModelDto>? lstGiftValues { get; set; }
    public string UnitName { get; set; }
}

public class GiftValuesForStoreGetAllProductModelDto
{
    public decimal Value { get; set; }
    public string UnitName { get; set; }
    public string ProductModelName { get; set; }
}

public class OffsForStoreGetAllProductModelDto
{
    public decimal OffValue { get; set; }
    public string OffTypeName { get; set; }
    public decimal Value { get; set; }
}