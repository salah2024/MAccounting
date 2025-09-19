namespace Accounting.Application.Services.Common.StorehouseReceiptAutoDocumenting;

public class GetAllProductModelPropertySubPropertyIdsForStorehouseReceiptAutoDto
{
    public Guid PropertyId { get; set; }
    public string PropertyName { get; set; }
    public string SubPropertyName { get; set; }
    public DateTime InsertDateTime { get; set; }
}
