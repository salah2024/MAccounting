namespace Accounting.Application.Services.Store.Common;

public class GetAllProductModelPropertySubPropertyIdsDto
{
    public Guid PropertyId { get; set; }
    public string PropertyName { get; set; }
    public string SubPropertyName { get; set; }
    public DateTime InsertDateTime { get; set; }
}
