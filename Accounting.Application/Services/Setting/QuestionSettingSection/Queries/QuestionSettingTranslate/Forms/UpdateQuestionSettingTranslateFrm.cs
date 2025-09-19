namespace Accounting.Application.Services.Setting.QuestionSettingSection.Queries.QuestionSettingTranslate.Forms;

public class UpdateQuestionSettingTranslateFrm
{
    public Guid QuestionSettingTranslateId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public Guid LanguageId { get; set; }
}