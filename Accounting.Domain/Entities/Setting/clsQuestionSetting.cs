using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.QuestionSetting;
using Accounting.Domain.Entities.StoreHouseReceipt;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Setting;

[Table("tblQuestionSetting")]
public class clsQuestionSetting : clsBaseEntity
{
    public string Question { get; set; }
    public string Description { get; set; }
    public string Abbreviation { get; set; }
    /// <summary>
    /// متناظر در
    /// BaseInfoType
    /// </summary>
    public string? CorrespondingInBaseInfoType { get; set; }
    public string ObjectShowTypeName { get; set; }
    public int Order { get; set; }
    public virtual ICollection<clsSetting> Settings { get; set; }
    public virtual ICollection<clsQuestionSettingTranslate> QuestionSettingTranslates { get; set; }
    public virtual ICollection<clsAccountingHeadStoreHouseReceipt> AccountingHeadStoreHouseReceipts { get; set; }
    public virtual ICollection<clsAccountingHeadStoreHouseReceiptPayingTypeMixed> AccountingHeadStoreHouseReceiptPayingTypeMixeds { get; set; }
}