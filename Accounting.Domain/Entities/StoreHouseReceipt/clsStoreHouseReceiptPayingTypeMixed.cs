using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.StoreHouseReceipt;

[Table("tblStoreHouseReceiptPayingTypeMixed")]
public class clsStoreHouseReceiptPayingTypeMixed:clsBaseEntity
{
    [ForeignKey("StoreHouseReceipt")]
    public Guid StoreHouseReceiptId { get; set; }
    public clsStoreHouseReceipt StoreHouseReceipt { get; set; }



    [ForeignKey("PayingType")]
    public Guid PayingTypeId { get; set; }
    public clsBaseInfo PayingType { get; set; }




    [Column(TypeName = "decimal(18, 3)")]
    public decimal ValuePrice { get; set; }





    [Column(TypeName = "decimal(24, 12)")]
    public decimal ValuePriceInBaseCurrency { get; set; }





    /// <summary>
    /// شماره پیگیری رسید
    /// </summary>
    public string? NumOfDoc { get; set; }



    //موقع درج  چه ریویو ای در حواله انبار فعال بوده است
    //بعدا برای تاریخچه مورد نیاز است
    //توسط این فیلد مشخص میشود که حواله انبار فعال در موقع درج این رکورد کدام بوده است
    public long StoreHouseReceiptReviewNumber { get; set; }



    public virtual ICollection<clsStoreHouseReceiptPayingTypeMixedDocsMedia> StoreHouseReceiptPayingTypeMixedDocsMedias { get; set; }
    public virtual ICollection<clsAccountingHeadStoreHouseReceiptPayingTypeMixed> AccountingHeadStoreHouseReceiptPayingTypeMixeds { get; set; }
    public virtual ICollection<clsStoreHouseReceiptPayingTypeMixedChequePaper> StoreHouseReceiptPayingTypeMixedChequePapers { get; set; }
}