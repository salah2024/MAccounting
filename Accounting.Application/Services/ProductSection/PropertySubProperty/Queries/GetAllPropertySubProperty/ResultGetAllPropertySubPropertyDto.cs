namespace Accounting.Application.Services.ProductSection.PropertySubProperty.Queries.GetAllPropertySubProperty;

public class ResultGetAllPropertySubPropertyDto
{
    public Guid PropertyId { get; set; }
    public string PropertyName { get; set; }
    public List<resultSubPropertyDto> lstSubProperty { get; set; }
}