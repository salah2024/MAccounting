namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetAllProductAndProductModelForPMSHR;

public class ResultGetAllProductAndProductModelForPMSHRDto
{
    public Guid ProductModelId { get; set; }
    public Guid CategoryId { get; set; }
    public Guid? BrandId { get; set; }
    public string ProductName { get; set; }
    public string ProductModelName { get; set; }
    public string Code { get; set; }
    public string BrandName { get; set; }
    public decimal? ProfitRate { get; set; }
    public string ProfitRateTypeName { get; set; }
    public List<string> lstBarcode { get; set; }
    public List<PSForProductAndProductModelDto> lstPS { get; set; }
}
public class PSForProductAndProductModelDto
{
    public Guid PropertyId { get; set; }
    public Guid? SubPropertyId { get; set; }
    public string PropertyName { get; set; }
    public string SubPropertyName { get; set; }
}