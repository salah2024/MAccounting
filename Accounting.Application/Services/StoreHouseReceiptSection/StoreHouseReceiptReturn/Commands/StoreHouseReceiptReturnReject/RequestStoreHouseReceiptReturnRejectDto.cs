namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceiptReturn.Commands.StoreHouseReceiptReturnReject;

public class RequestStoreHouseReceiptReturnRejectDto
{
    public Guid StoreHouseReceiptReturnId { get; set; }
    public string Description { get; set; }
}
