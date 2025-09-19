namespace Accounting.Application.Services.AccountingHeadSection.AccountingHeadTranslate.Forms;

public class UpdateAccountingHeadTranslateFrm
{
    public Guid AccountingHeadTranslateId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public Guid LanguageId { get; set; }
}