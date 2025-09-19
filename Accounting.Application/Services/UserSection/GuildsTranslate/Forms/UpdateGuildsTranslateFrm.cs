namespace Accounting.Application.Services.UserSection.GuildsTranslate.Forms;

public class UpdateGuildsTranslateFrm
{
    public Guid GuildsTranslateId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public Guid LanguageId { get; set; }
}