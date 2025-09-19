namespace Accounting.Application.Services.ProductSection.ProductModel.Commands.InsertNewProductModelPropertySubProperty;

public class PropertyIdForInsertPropertySubPropertyInProductModel
{
    public Guid PropertyId { get; set; }
    public List<Guid> lstSubPropertyIds { get; set; }
}