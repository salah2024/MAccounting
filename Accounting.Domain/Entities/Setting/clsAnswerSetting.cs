using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Setting
{
    [Table("tblAnswerSetting")]
    public class clsAnswerSetting:clsBaseEntity
    {
        public string Answer { get; set; }
        public virtual ICollection<clsQuestionAnswerSetting> QuestionAnswerSettings { get; set; }
    }
}
