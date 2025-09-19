namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetProductModelStoreHouseReceiptWithId;



public class PropertySubPropertyWithIdDto
{
    public Guid PropertyId { get; set; }
    public List<SubPropertiesDto> lstSubProperties { get; set; }
}