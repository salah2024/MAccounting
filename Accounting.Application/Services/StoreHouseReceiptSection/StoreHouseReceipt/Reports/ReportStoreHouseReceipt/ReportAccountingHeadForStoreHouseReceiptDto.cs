namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Reports.ReportStoreHouseReceipt;

public class ReportAccountingHeadForStoreHouseReceiptDto
{
    public string AccountingHeadName { get; set; }
    public string QuestionSettingName { get; set; }
    public string Abbreviation { get; set; }
}

public class ReportAccountingHeadForStoreHouseReceiptForPayingTypeMixDto
{
    public Guid StoreHouseReceiptPayingTypeMixedId { get; set; }
    public string AccountingHeadName { get; set; }
    public string QuestionSettingName { get; set; }
    public string Abbreviation { get; set; }
    public string PayingTypeName { get; set; }
    public string? NumOfDoc { get; set; }
    public decimal ValuePrice { get; set; }
}

