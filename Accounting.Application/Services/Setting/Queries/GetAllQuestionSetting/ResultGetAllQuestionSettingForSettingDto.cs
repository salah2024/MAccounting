namespace Accounting.Application.Services.Setting.Queries.GetAllQuestionSetting;

public class ResultGetAllQuestionSettingForSettingDto
{
    public Guid Id { get; set; }
    public string Question { get; set; }
    public string ObjectShowTypeName { get; set; }
    public List<AnswersGetAllQuestionSettingForSettingDto> lstAnswers { get; set; }
    public int Order { get; set; }
}