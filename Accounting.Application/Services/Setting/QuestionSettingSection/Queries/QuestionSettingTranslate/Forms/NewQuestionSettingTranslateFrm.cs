namespace Accounting.Application.Services.Setting.QuestionSettingSection.Queries.QuestionSettingTranslate.Forms;

public class NewQuestionSettingTranslateFrm
{
    public Guid QuestionSettingId { get; set; }
    public Guid LanguageId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

}