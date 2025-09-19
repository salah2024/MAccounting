namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetCategoryForPMSHR;



public class ResultGetCategoryForPMSHRDto
{
    public Guid? ParentId { get; set; }
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; }
    public bool IsNode { get; set; }
}