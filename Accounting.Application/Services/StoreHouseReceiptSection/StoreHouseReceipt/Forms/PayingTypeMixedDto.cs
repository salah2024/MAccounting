namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Forms;

public class PayingTypeMixedDto
{
    public Guid PayingTypeId { get; set; }
    public decimal ValuePrice { get; set; }
    public List<AccountingHeadStoreHouseReceiptPayingTypeMixedDto> lstAHSHRPM { get; set; }
    public List<PayingTypeMixedDocsDto>? lstPTMDocs { get; set; }
    public List<InsertPayingTypeMixedChequePaperDto>? lstPayingTypeMixChequePaper { get; set; }
}