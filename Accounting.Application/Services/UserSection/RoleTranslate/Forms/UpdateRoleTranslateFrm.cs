namespace Accounting.Application.Services.UserSection.RoleTranslate.Forms;

public class UpdateRoleTranslateFrm
{
    public Guid RoleTranslateId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public Guid LanguageId { get; set; }
}