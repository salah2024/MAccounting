namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceiptReturn.Queries.GetAllStoreHouseReceiptReturn;

public class ResultGetAllStoreHouseReceiptReturnDto
{
    public Guid Id { get; set; }
    public string StoreHouseReceiptCode { get; set; }
    public string UserName { get; set; }
    public DateTime StoreHouseReceiptDate { get; set; }
    public bool? Confirm { get; set; }
}