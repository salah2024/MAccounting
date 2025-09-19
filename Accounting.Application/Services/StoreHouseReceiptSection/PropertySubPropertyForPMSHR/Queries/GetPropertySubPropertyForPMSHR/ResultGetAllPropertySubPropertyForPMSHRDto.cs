namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetPropertySubPropertyForPMSHR;



public class ResultGetAllPropertySubPropertyForPMSHRDto
{
    public Guid PropertyId { get; set; }
    public string PropertyName { get; set; }
    public List<SubPropertiesDto> lstSubProperty { get; set; }
}