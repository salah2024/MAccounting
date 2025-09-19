using Accounting.Domain.Entities.BankAndCheque;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.StoreHouseReceipt;

[Table("tblStorehouseReceiptChequePaper")]
public class clsStorehouseReceiptChequePaper:clsBaseEntity
{
    [ForeignKey("ChequePaper")]
    public Guid ChequePaperId { get; set; }
    public clsChequePaper ChequePaper { get; set; }
    [ForeignKey("StoreHouseReceipt")]
    public Guid StorehouseReceiptId { get; set; }
    public clsStoreHouseReceipt StoreHouseReceipt { get; set; }



    [Column(TypeName = "decimal(18, 3)")]
    public decimal Value { get; set; }


    /// <summary>
    /// در صورتی که برای فاکتور ارزی غیر از ارز جاری سیستم تعیین گردد، طبق جدول نرخ تبدیل، 
    /// مبلغ را حساب نموده و بر مبنای ارز جاری سیستم در این فیلد درج مینماییم
    /// </summary>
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
    //public long StoreHouseReceiptReviewNumber { get; set; }
    public ICollection<clsStorehouseReceiptChequePaperHistory>  storehouseReceiptChequePaperHistories { get; set; }
}