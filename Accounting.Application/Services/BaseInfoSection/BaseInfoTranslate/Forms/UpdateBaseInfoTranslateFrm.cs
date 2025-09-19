namespace Accounting.Application.Services.BaseInfoSection.BaseInfoTranslate.Forms;

public class UpdateBaseInfoTranslateFrm
{
    public Guid BaseInfoTranslateId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public Guid LanguageId { get; set; }
}