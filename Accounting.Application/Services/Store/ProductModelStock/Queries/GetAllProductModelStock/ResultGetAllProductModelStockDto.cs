using Accounting.Application.Services.Store.ProductModelStock.Queries.GetAllProductModelWithCategoryIdForInsertProductModelStock;

namespace Accounting.Application.Services.Store.ProductModelStock.Queries.GetAllProductModelStock;

public class ResultGetAllProductModelStockDto
{
    public Guid ProductModelStockId { get; set; }
    public Guid ProductId { get; set; }
    public Guid ProductModelId { get; set; }
    public DateTime? ProductDate { get; set; }
    public DateTime? ExpireDate { get; set; }
    public string StorehouseName { get; set; }
    public Guid? ProductModelMediaId { get; set; }
    public string CategoryName { get; set; }
    public string ProductName { get; set; }
    public string ProductDescription { get; set; }
    public string Code { get; set; }
    public decimal SellPrice { get; set; }
    public long StockCount { get; set; }
    public string AdditionalCode { get; set; }
    public string BrandName { get; set; }
    public string ProductModelName { get; set; }
    public string ProductModelDescription { get; set; }
    public List<ActivePModelStockOffInDateDto> ActivePMSOD { get; set; }
    public List<PropertySubPropertyForInsertProductModelStockDto> lstPropertySubProperties { get; set; }
}

public class ActivePModelStockOffInDateDto
{
    public Guid PModelStockOffInDateId { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public string UnitName { get; set; }
    public List<PMOffForGetAllProductModelStockDto>? lstOffs { get; set; }
    public List<ProductModelGiftForGetAllProductModelStockDto>? lstGifts { get; set; }
    public string UseForName { get; set; }
}

public class PMOffForGetAllProductModelStockDto
{
    public Guid PMOffId { get; set; }
    public decimal Value { get; set; }
    public decimal OffValue { get; set; }
    public string OffTypeName { get; set; }

}

public class ProductModelGiftForGetAllProductModelStockDto
{
    public Guid PMGiftId { get; set; }
    public List<GiftValuesForStoreGetAllProductModelStockForOffDto> lstGiftValues { get; set; }
    public decimal Value { get; set; }
}

public class GiftValuesForStoreGetAllProductModelStockForOffDto
{
    public decimal Value { get; set; }
    public string UnitName { get; set; }
    public string ProductModelName { get; set; }
}