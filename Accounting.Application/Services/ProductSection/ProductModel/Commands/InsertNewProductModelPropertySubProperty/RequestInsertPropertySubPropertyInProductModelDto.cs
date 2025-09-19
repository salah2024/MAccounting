namespace Accounting.Application.Services.ProductSection.ProductModel.Commands.InsertNewProductModelPropertySubProperty;

public class RequestInsertPropertySubPropertyInProductModelDto
{
    public Guid ProductModelId { get; set; }
    public List<PropertyIdForInsertPropertySubPropertyInProductModel> lstPropertyIds { get; set; }
}