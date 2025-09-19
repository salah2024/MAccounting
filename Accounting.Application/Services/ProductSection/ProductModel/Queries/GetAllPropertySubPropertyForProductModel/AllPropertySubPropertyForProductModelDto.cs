namespace Accounting.Application.Services.ProductSection.ProductModel.Queries.GetAllPropertySubPropertyForProductModel;

public class AllPropertySubPropertyForProductModelDto
{
    public Guid PropertyId { get; set; }
    public Guid? SubPropertyId { get; set; }
    public string SubPropertyName { get; set; }
}