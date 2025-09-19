namespace Accounting.Application.Services.SellFactorSection.SellFactor.Forms;

public class PayingTypeMixedForSellFactorInsertDto
{
    public Guid PayingTypeId { get; set; }
    public decimal ValuePrice { get; set; }
    public List<AccountingHeadSellFactorPayingTypeMixedDto> lstAHSFPM { get; set; }
    public List<SellFactorInsertPayingTypeMixedChequePaperDto>? lstPayingTypeMixChequePaper { get; set; }
}
public class AccountingHeadSellFactorPayingTypeMixedDto
{
    public Guid AccountingHeadId { get; set; }
    public Guid QuestionSettingId { get; set; }
}
public class SellFactorInsertPayingTypeMixedChequePaperDto
{
    public string BackNumber { get; set; }
    public decimal Value { get; set; }
    public string SerialNumber { get; set; }
    public Guid UserId { get; set; }
    public string OwnerCheque { get; set; }
    public Guid BankId { get; set; }
    public string BranchName { get; set; }
    public string AccountNum { get; set; }
    public DateTime IssuanceDate { get; set; }
    public DateTime DueDate { get; set; }
    public string Description { get; set; }
}