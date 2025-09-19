using Accounting.Domain.Entities.AccountingHead;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Setting;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.StoreHouseReceipt;

[Table("tblAccountingHeadStoreHouseReceipt")]
public class clsAccountingHeadStoreHouseReceipt:clsBaseEntity
{
    [ForeignKey("AccountingHead")]
    public Guid AccountingHeadId { get; set; }
    public virtual clsAccountingHead AccountingHead { get; set; }
    [ForeignKey("StoreHouseReceipt")]
    public Guid StoreHouseReceiptId { get; set; }
    public virtual clsStoreHouseReceipt StoreHouseReceipt { get; set; }
    [ForeignKey("QuestionSetting")]
    public Guid QuestionSettingId { get; set; }
    public clsQuestionSetting QuestionSetting { get; set; }
    /// <summary>
    /// کاربر انتخاب شده برای سرفصل انتخابی در صورتیکه شخص اجبار باشد
    /// </summary>
    public Guid? UserId { get; set; }

    //موقع درج  چه ریویو ای در حواله انبار فعال بوده است
    //بعدا برای تاریخچه مورد نیاز است
    //توسط این فیلد مشخص میشود که حواله انبار فعال در موقع درج این رکورد کدام بوده است
    public long StoreHouseReceiptReviewNumber { get; set; }
}