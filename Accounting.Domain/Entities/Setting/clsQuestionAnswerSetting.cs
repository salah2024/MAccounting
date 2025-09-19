using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Setting
{
    [Table("tblQuestionAnswerSetting")]
    public class clsQuestionAnswerSetting:clsBaseEntity
    {
        [ForeignKey("QuestionSetting")]
        public Guid QuestionId { get; set; }
        public virtual clsQuestionSetting QuestionSetting { get; set; }
        [ForeignKey("AnswerSetting")]
        public Guid AnswerId { get; set; }
        public virtual clsAnswerSetting AnswerSetting { get; set; }
    }
}
