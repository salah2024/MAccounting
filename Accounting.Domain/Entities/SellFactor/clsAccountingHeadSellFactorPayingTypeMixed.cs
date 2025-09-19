using Accounting.Domain.Entities.AccountingHead;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Setting;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.SellFactor;

[Table("tblAccountingHeadSellFactorPayingTypeMixed")]
public class clsAccountingHeadSellFactorPayingTypeMixed : clsBaseEntity
{
    [ForeignKey("AccountingHead")]
    public Guid AccountingHeadId { get; set; }
    public virtual clsAccountingHead AccountingHead { get; set; }
    [ForeignKey("SellFactorPayingTypeMixed")]
    public Guid SellFactorPayingTypeMixedId { get; set; }
    public virtual clsSellFactorPayingTypeMixed SellFactorPayingTypeMixed { get; set; }
    [ForeignKey("QuestionSetting")]
    public Guid QuestionSettingId { get; set; }
    public clsQuestionSetting QuestionSetting { get; set; }
    /// <summary>
    /// کاربر انتخاب شده برای سرفصل انتخابی در صورتیکه شخص اجبار باشد
    /// </summary>
    public Guid? UserId { get; set; }
    //موقع درج،  چه ریویو ای در فاکتور فروش فعال بوده است
    //بعدا برای تاریخچه مورد نیاز است
    //توسط این فیلد مشخص میشود که فاکتور فروش فعال در موقع درج این رکورد کدام بوده است
    public long SellFactorReviewNumber { get; set; }
}