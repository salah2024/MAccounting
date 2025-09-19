namespace Accounting.Application.Services.UserSection.UserGroupTranslate.Forms;

public class NewUserGroupTranslateFrm
{
    public Guid UserGroupId { get; set; }
    public Guid LanguageId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
}