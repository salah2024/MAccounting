namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Queries.GetUnitsForPMSHReceiptValues;

public class ResultUnitsForPMSHReceiptValuesDto
{
    public Guid UnitId { get; set; }
    public string UnitName { get; set; }
    public string UnitBaseName { get; set; }
    public int Level { get; set; }
    public long NumIncludedFromPreviousLevel { get; set; }
}