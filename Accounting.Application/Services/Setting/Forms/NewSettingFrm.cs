namespace Accounting.Application.Services.Setting.Forms;

public class NewSettingFrm
{
    public Guid QuestionId { get; set; }
    public string? AnswerValueText { get; set; } = "";
    public decimal? AnswerValue { get; set; }
    public Guid? AnswerValueTypeId { get; set; }
    public Guid? AnswerId { get; set; }
    public bool? AnswerBool { get; set; }
    //public string ObjectShowTypeName { get; set; }
    public Guid AccountingHeadId { get; set; }

}