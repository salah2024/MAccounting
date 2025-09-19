namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetPropertySubPropertyForPMSHR;



public class GetAllPropertySubPropertySeparateDto
{
    public Guid PropertyId { get; set; }
    public string PropertyName { get; set; }
    public Guid? SubPropertyId { get; set; }
    public string SubPropertyName { get; set; }
}