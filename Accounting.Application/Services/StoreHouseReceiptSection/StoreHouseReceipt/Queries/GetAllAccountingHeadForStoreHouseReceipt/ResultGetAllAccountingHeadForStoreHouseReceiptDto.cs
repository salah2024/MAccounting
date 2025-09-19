namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllAccountingHeadForStoreHouseReceipt;



public class ResultGetAllAccountingHeadForStoreHouseReceiptDto
{
    public Guid Id { get; set; }
    public Guid? ParentId { get; set; }
    public string Name { get; set; }
    public string Code { get; set; }
    public bool IsPerson { get; set; }
    public bool IsNode { get; set; }
}