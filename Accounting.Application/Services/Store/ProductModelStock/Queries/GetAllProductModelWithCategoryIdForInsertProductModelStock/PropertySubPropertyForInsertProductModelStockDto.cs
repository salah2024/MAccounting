namespace Accounting.Application.Services.Store.ProductModelStock.Queries.GetAllProductModelWithCategoryIdForInsertProductModelStock;



public class PropertySubPropertyForInsertProductModelStockDto
{
    public Guid PropertySubPropertyId { get; set; }
    public Guid PropertyId { get; set; }
    public string PropertyName { get; set; }
    public string SubPropertyName { get; set; }
}