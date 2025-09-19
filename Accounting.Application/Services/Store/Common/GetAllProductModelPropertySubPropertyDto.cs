namespace Accounting.Application.Services.Store.Common;

public class GetAllProductModelPropertySubPropertyDto
{
    public Guid PropertyId { get; set; }
    public string PropertyName { get; set; }
    public List<string> lstSubPropertyName { get; set; }
}
