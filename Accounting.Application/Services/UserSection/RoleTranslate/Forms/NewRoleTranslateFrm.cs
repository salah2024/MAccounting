namespace Accounting.Application.Services.UserSection.RoleTranslate.Forms;

public class NewRoleTranslateFrm
{
    public Guid RoleId { get; set; }
    public Guid LanguageId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
}