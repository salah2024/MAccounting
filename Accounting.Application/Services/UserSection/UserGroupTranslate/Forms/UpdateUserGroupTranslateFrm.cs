namespace Accounting.Application.Services.UserSection.UserGroupTranslate.Forms;

public class UpdateUserGroupTranslateFrm
{
    public Guid UserGroupTranslateId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public Guid LanguageId { get; set; }
}