namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Commands.InsertNewStoreHouseReceipt;



public class WorkFollowForInsertNewStoreHouseReceiptDto
{
    public Guid RoleReceiverId { get; set; }
    public Guid UserReceiverId { get; set; }
    public int Order { get; set; }
}