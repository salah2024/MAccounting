namespace Accounting.Application.Services.BaseInfoSection.BaseInfoTypeTranslate.Forms;

public class NewBaseInfoTypeTranslateFrm
{
    public Guid BaseInfoTypeId { get; set; }
    public Guid LanguageId { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
       
}