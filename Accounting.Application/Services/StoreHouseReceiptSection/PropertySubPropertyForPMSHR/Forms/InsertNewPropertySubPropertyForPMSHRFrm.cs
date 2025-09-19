namespace Accounting.Application.Services.StoreHouseReceiptSection.PropertySubPropertyForPMSHR.Forms;

public class InsertNewPropertySubPropertyForPMSHRFrm
{
    public Guid ProductModelStoreHouseReceiptId { get; set; }
    public List<PropertySubPropertyIdsDto> lstPropertySubPropertyIds { get; set; }
}
public class PropertySubPropertyIdsDto
{
    public Guid PropertyId { get; set; }
    public List<Guid> lstSubPropertyIds { get; set; }
    //public Guid SubPropertyId { get; set; }
}