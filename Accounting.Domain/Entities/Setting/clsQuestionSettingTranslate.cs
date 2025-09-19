using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Setting;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.QuestionSetting;

[Table("tblQuestionSettingTranslate")]
public class clsQuestionSettingTranslate:clsBaseEntity
{
    [ForeignKey("QuestionSetting")]
    public Guid QuestionSettingId { get; set; }
    public clsQuestionSetting QuestionSetting { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    [ForeignKey("Language")]
    public Guid LanguageId { get; set; }
    public clsBaseInfo Language { get; set; }
}