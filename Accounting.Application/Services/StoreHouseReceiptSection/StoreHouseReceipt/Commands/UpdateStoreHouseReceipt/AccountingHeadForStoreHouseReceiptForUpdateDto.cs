namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Commands.UpdateStoreHouseReceipt;

public class AccountingHeadForStoreHouseReceiptForUpdateDto
{
    public Guid AccountingHeadId { get; set; }
    public Guid QuestionSettingId { get; set; }
    public Guid? UserId { get; set; }
}