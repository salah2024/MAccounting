namespace Accounting.Application.Services.Store.ProductModel.Queries.GetProductModelWithAdditionalCode;

public class ProductModelWithAdditionalCodePropertySubPropertyDto
{
    public Guid PropertyId { get; set; }
    public string PropertyName { get; set; }
    public List<string> lstSubPropertyName { get; set; }
}