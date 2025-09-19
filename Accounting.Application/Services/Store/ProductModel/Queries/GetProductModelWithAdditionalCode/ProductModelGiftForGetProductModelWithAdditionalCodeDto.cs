namespace Accounting.Application.Services.Store.ProductModel.Queries.GetProductModelWithAdditionalCode;

public class ProductModelGiftForGetProductModelWithAdditionalCodeDto
{
    public List<GiftValuesForGetProductModelWithAdditionalCodeDto>? lstGiftValues { get; set; }
    public decimal Value { get; set; }
    public string UnitName { get; set; }
}