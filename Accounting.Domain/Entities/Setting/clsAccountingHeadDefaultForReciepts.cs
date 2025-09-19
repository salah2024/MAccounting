using Accounting.Domain.Entities.AccountingHead;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Setting;

[Table("tblAccountingHeadDefaultForReciepts")]
public class clsAccountingHeadDefaultForReciepts:clsBaseEntity
{
    [ForeignKey("AccountingHead")]
    public Guid AccountingHeadId { get; set; }
    public clsAccountingHead AccountingHead { get; set; }
    [ForeignKey("QuestionSetting")]
    public Guid QuestionSettingId { get; set; }
    public virtual clsQuestionSetting QuestionSetting { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public bool IsActive { get; set; } = true;
    /// <summary>
    /// 1-بستانکار----Creditor
    /// 2-بدهکار----Debtor
    /// 3-خنثی----Neutral
    /// 
    /// For Get All fields have to select on BaseInfoType Table With TypeName="Nature"
    /// </summary>
    //[ForeignKey("BaseInfoNature")]
    //public Guid Nature { get; set; }
    //public virtual clsBaseInfo BaseInfoNature { get; set; }
}