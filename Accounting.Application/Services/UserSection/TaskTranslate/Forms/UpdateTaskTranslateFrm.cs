namespace Accounting.Application.Services.UserSection.TaskTranslate.Forms;

public class UpdateTaskTranslateFrm
{
    public Guid TaskTranslateId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public Guid LanguageId { get; set; }
}