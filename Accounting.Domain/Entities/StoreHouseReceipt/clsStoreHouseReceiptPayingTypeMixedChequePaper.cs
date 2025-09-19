using Accounting.Domain.Entities.BankAndCheque;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.StoreHouseReceipt;

[Table("tblStoreHouseReceiptPayingTypeMixedChequePaper")]
public class clsStoreHouseReceiptPayingTypeMixedChequePaper : clsBaseEntity
{
    [ForeignKey("ChequePaper")]
    public Guid ChequePaperId { get; set; }
    public clsChequePaper ChequePaper { get; set; }


    [ForeignKey("StoreHouseReceiptPayingTypeMixed")]
    public Guid StorehouseReceiptPayingTypeMixedId { get; set; }
    public clsStoreHouseReceiptPayingTypeMixed StoreHouseReceiptPayingTypeMixed { get; set; }




    [Column(TypeName = "decimal(18, 3)")]
    public decimal Value { get; set; }




    [Column(TypeName = "decimal(24, 12)")]
    public decimal ValueInBaseCurrency { get; set; }



    public DateTime IssuanceDate { get; set; }//تاریخ صدور


    public DateTime DueDate { get; set; }//تاریخ سررسید


    public bool IsChequeOfDay { get; set; }


    public bool? IsUpdate { get; set; }


    /// <summary>
    /// موقع ویرایش یک واحد به این عدد اضافه میشود که مشخص کننده ورژن ویرایش میباشد
    /// توسط این فیلد میتوان به تاریخچه دسترسی داشت
    /// </summary>
    public long review { get; set; }
    //موقع درج  چه ریویو ای در حواله انبار فعال بوده است
    //بعدا برای تاریخچه مورد نیاز است
    //توسط این فیلد مشخص میشود که حواله انبار فعال در موقع درج این رکورد کدام بوده است
    //public long StoreHouseReceiptReviewNumber { get; set; }

    public ICollection<clsStoreHouseReceiptPayingTypeMixedChequePaperHistory> storeHouseReceiptPayingTypeMixedChequePaperHistories { get; set; }
}