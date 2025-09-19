namespace Accounting.Application.Services.Store.ProductModel.Queries.GetProductModelWithAdditionalCode;

public class ResultGetProductModelWithAdditionalCodeDto
{
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; }
    public string ProductName { get; set; }
    public string BrandFileName { get; set; }
    public string BrandFilePath { get; set; }
    public string BrandName { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string AdditionalCode { get; set; }
    public OffProductModelStockForGetProductModelWithAdditionalCodeDto? Off { get; set; }
    public List<ProductModelWithAdditionalCodeImagesDto>? lstImages { get; set; }
    public List<ProductModelWithAdditionalCodePropertySubPropertyIdsDto>? lstPMPSIds { get; set; }
    public List<ProductModelWithAdditionalCodePropertySubPropertyStringDto>? lstPMPS { get; set; }
    public List<ProductModelStockForStoreProductDetailsDto> lstProductModelStockForStore { get; set; }
    public List<ProductModelUnitForStoreProductDetailsDto> lstProductModelUnitForStoreProductDetails { get; set; }
}