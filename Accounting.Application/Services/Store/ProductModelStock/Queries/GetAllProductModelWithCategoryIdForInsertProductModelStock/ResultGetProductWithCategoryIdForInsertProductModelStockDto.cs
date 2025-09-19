namespace Accounting.Application.Services.Store.ProductModelStock.Queries.GetAllProductModelWithCategoryIdForInsertProductModelStock;



public class ResultGetProductWithCategoryIdForInsertProductModelStockDto
{
    public Guid ProductId { get; set; }
    public Guid ProductModelId { get; set; }
    public string CategoryName { get; set; }
    public string ProductName { get; set; }
    public string ProductDescription { get; set; }
    public string Code { get; set; }
    public string AdditionalCode { get; set; }
    public string BrandName { get; set; }
    public string ProductModelName { get; set; }
    public string ProductModelDescription { get; set; }
    public List<PropertySubPropertyForInsertProductModelStockDto> lstPropertySubProperties { get; set; }
    //public List<ProductModelForInsertProductModelStockDto> lstProductModelForProductList { get; set; }
}