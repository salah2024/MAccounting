namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceiptReturn.Queries.GetAllProductModelInStoreHouseReceiptReturn;

public class ResultGetAllProductModelInStoreHouseReceiptReturnDto
{
    public Guid Id { get; set; }
    public long ReturnCount { get; set; }
    public string ProductName { get; set; }
    public string ProductModelName { get; set; }
}
