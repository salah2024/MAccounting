namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptWithId;

public class AccountingHeadForStoreHouseReceiptDto
{
    public Guid AccountingHeadId { get; set; }
    public Guid QuestionSettingId { get; set; }
    public Guid? UserId { get; set; }
    public string Abbreviation { get; set; }
    public bool IsPerson { get; set; }
}