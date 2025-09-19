namespace Accounting.Application.Services.BaseInfoSection.BaseInfoTypeTranslate.Forms;

public class UpdateBaseInfoTypeTranslateFrm
{
    public Guid BaseInfoTypeTranslateId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public Guid LanguageId { get; set; }
}