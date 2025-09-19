namespace Accounting.Application.Services.UserSection.TaskTranslate.Forms;

public class NewTaskTranslateFrm
{
    public Guid TaskId { get; set; }
    public Guid LanguageId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
}