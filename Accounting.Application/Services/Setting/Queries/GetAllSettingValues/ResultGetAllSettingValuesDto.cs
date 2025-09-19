namespace Accounting.Application.Services.Setting.Queries.GetAllSettingValues;

public class ResultGetAllSettingValuesDto
{
    public Guid QuestionId { get; set; }
    public decimal? AnswerValue { get; set; }
    public Guid? AnswerValueTypeId { get; set; }
    public Guid? AnswerInBaseInfoId { get; set; }
    public bool? AnswerBool { get; set; }
    //public string ObjectShowTypeName { get; set; }
}