using Accounting.Domain.Entities.AccountingHead;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Setting;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.StoreHouseReceipt;

[Table("tblAccountingHeadStoreHouseReceiptPayingTypeMixed")]
public class clsAccountingHeadStoreHouseReceiptPayingTypeMixed:clsBaseEntity
{
    [ForeignKey("AccountingHead")]
    public Guid AccountingHeadId { get; set; }
    public virtual clsAccountingHead AccountingHead { get; set; }
    [ForeignKey("StoreHouseReceiptPayingTypeMixed")]
    public Guid StoreHouseReceiptPayingTypeMixedId { get; set; }
    [ForeignKey("QuestionSetting")]
    public Guid QuestionSettingId { get; set; }
    public clsQuestionSetting QuestionSetting { get; set; }
    //موقع درج  چه ریویو ای در حواله انبار فعال بوده است
    //بعدا برای تاریخچه مورد نیاز است
    //توسط این فیلد مشخص میشود که حواله انبار فعال در موقع درج این رکورد کدام بوده است
    public long StoreHouseReceiptReviewNumber { get; set; }
    public virtual clsStoreHouseReceiptPayingTypeMixed StoreHouseReceiptPayingTypeMixed { get; set; }
}