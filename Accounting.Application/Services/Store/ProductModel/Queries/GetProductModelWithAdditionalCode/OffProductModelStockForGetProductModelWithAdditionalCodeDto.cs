namespace Accounting.Application.Services.Store.ProductModel.Queries.GetProductModelWithAdditionalCode;

public class OffProductModelStockForGetProductModelWithAdditionalCodeDto
{
    public List<PMOffForGetProductModelWithAdditionalCodeDto>? lstOffs { get; set; }
    public List<ProductModelGiftForGetProductModelWithAdditionalCodeDto>? lstGifts { get; set; }
    public string UnitName { get; set; }
}