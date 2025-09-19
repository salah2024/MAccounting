namespace Accounting.Application.Services.SellFactorSection.SellFactor.Forms;

public class PayingTypeMixedForSellFactorInsertUSFDto
{
    public Guid PayingTypeId { get; set; }
    public decimal ValuePrice { get; set; }
    /// <summary>
    /// شماره پیگیری رسید
    /// </summary>
    public string? NumOfDoc { get; set; }
    public List<AccountingHeadSellFactorPayingTypeMixedUSFDto> lstAHSFPM { get; set; }
    public List<SellFactorInsertPayingTypeMixedChequePaperUSFDto>? lstPayingTypeMixChequePaper { get; set; }
}