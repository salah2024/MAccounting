namespace Accounting.Application.Services.Store.ProductModelOff.Queries.StoreGetAllProductModelForProductModelOff;

public class ResultGetAllProductModelForProductModelOffDto
{
    public Guid ProductModelStockId { get; set; }
    public Guid ProductId { get; set; }
    public Guid ProductModelId { get; set; }
    public string ProductName { get; set; }
    public string ProductModelName { get; set; }
    public string CategoryName { get; set; }
    public Guid CategoryId { get; set; }
    public Guid? ProductModelMediaId { get; set; }
    public string Code { get; set; }
    public string AdditionalCode { get; set; }
    public string ProductDescription { get; set; }
    public string ProductModelDescription { get; set; }
    public string BrandName { get; set; }
    public long StockCount { get; set; }
    public string SellPrice { get; set; }
    public ActiveProductModelStockOffInDateDto ActivePMSOD {get;set;}
    public List<PropertySubPropertyForProductModelForGetAllProductModelOffDto> lstPropertySubProperties { get; set; }
}

public class ActiveProductModelStockOffInDateDto
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public string UnitName { get; set; }
    public List<PMOffForGetAllProductModelDto>? lstOffs { get; set; }
    public List<ProductModelGiftForGetAllProductModelDto>? lstGifts { get; set; }
    public string UseForName { get; set; }
}

public class PMOffForGetAllProductModelDto
{
    public decimal Value { get; set; }
    public decimal OffValue { get; set; }
    public string OffTypeName { get; set; }

}

public class ProductModelGiftForGetAllProductModelDto
{
    public List<GiftValuesForStoreGetAllProductModelForOffDto> lstGiftValues { get; set; }
    public decimal Value { get; set; }
    public string UnitName { get; set; }
}

public class GiftValuesForStoreGetAllProductModelForOffDto
{
    public decimal Value { get; set; }
    public string UnitName { get; set; }
    public string ProductModelName { get; set; }
}