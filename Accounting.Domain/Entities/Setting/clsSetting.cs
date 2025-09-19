using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Setting;

[Table("tblSetting")]
public class clsSetting:clsBaseEntity
{
    [ForeignKey("QuestionSetting")]
    public Guid QuestionId { get; set; }
    public virtual clsQuestionSetting QuestionSetting { get; set; }
    public string AnswerValueText { get; set; } = "";
    [Column(TypeName = "decimal(18, 8)")]
    public decimal? AnswerValue { get; set; }
    /// <summary>
    /// Num
    /// %
    /// currency
    /// For Get All fields have to select on BaseInfoType Table With TypeName="ValueType"
    /// </summary>
    [ForeignKey("AnswerValueType")]
    public Guid? AnswerValueTypeId { get; set; }
    public virtual clsBaseInfo? AnswerValueType { get; set; }
    [ForeignKey("Answer")]
    public Guid? AnswerInBaseInfoId { get; set; }
    public virtual clsBaseInfo? Answer { get; set; }
    /// <summary>
    /// True Or False
    /// </summary>
    public bool? AnswerBool { get; set; }
    public bool IsActive { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}