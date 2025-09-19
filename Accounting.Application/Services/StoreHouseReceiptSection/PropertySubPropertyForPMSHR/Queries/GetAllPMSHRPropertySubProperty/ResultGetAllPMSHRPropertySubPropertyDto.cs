namespace Accounting.Application.Services.StoreHouseReceiptSection.PropertySubPropertyForPMSHR.Queries.GetAllPMSHRPropertySubProperty;



public class ResultGetAllPMSHRPropertySubPropertyDto
{
    public Guid PropertySubPropertyForPMSHRId { get; set; }
    public Guid PropertyId { get; set; }
    public Guid? SubPropertyId { get; set; }
    public string PropertyName { get; set; }
    public string SubPropertyName { get; set; }
}