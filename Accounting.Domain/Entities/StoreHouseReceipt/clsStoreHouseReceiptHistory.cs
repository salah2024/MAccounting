using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.StoreHouseReceipt;

[Table("tblStoreHouseReceiptHistory")]
public class clsStoreHouseReceiptHistory : clsBaseEntity
{
    [ForeignKey("StoreHouseReceipt")]
    public Guid StoreHouseReceiptId { get; set; }
    public clsStoreHouseReceipt StoreHouseReceipt { get; set; }



    public string Code { get; set; }



    /// <summary>
    /// شماره فاکتور تامین کننده
    /// </summary>
    public string SupplierFactorCode { get; set; }



    public DateTime ReceiptDate { get; set; }


    public bool PayingStatus { get; set; } = false;


    public DateTime? PayingDate { get; set; }


    public DateTime StoreHouseReceiptDate { get; set; }


    public string? Description { get; set; }




    /// <summary>
    /// 1- بستانکاری
    /// 2- نقدی
    /// 3- چک
    /// 4- کارت خوان
    /// 5- کارت به کارت
    /// 6- ترکیبی
    /// </summary>
    /// 
    [ForeignKey("StoreHouseReceiptPayingType")]
    public Guid StoreHouseReceiptPayingTypeId { get; set; }
    public clsBaseInfo StoreHouseReceiptPayingType { get; set; }



    /// <summary>
    /// فروشنده
    /// </summary>
    /// 
    [ForeignKey("UserInfo")]
    public Guid? UserInfoId { get; set; }
    public clsUserInfo? UserInfo { get; set; }




    /// <summary>
    /// هزینه حمل بر عهده خریدار
    /// </summary>
    public bool? IsCarryPriceByOur { get; set; }



    /// <summary>
    /// 1- همراه با کالا سند شود
    /// 2- بصورت جدا سند گردد
    /// </summary>
    /// 
    [ForeignKey("carryPriceType")]
    public Guid? CarryPriceTypeId { get; set; }
    public clsBaseInfo? carryPriceType { get; set; }



    [Column(TypeName = "decimal(18, 3)")]
    public decimal CarryPrice { get; set; }



    /// <summary>
    /// در صورتی که برای فاکتور ارزی غیر از ارز جاری سیستم تعیین گردد، طبق جدول نرخ تبدیل، 
    /// مبلغ را حساب نموده و در این فیلد درج مینماییم
    /// </summary>
    [Column(TypeName = "decimal(18, 3)")]
    public decimal CarryPriceInBaseCurrency { get; set; }




    [Column(TypeName = "decimal(18, 3)")]
    public decimal OffOnStoreHouseReceipt { get; set; }



    /// <summary>
    /// در صورتی که برای فاکتور ارزی غیر از ارز جاری سیستم تعیین گردد، طبق جدول نرخ تبدیل، 
    /// مبلغ را حساب نموده و در این فیلد درج مینماییم
    /// </summary>

    [Column(TypeName = "decimal(18, 3)")]
    public decimal OffOnStoreHouseReceiptInBaseCurrency { get; set; }




    [ForeignKey("OffOnStoreHouseReceiptType")]
    public Guid OffOnStoreHouseReceiptTypeId { get; set; }
    public clsBaseInfo OffOnStoreHouseReceiptType { get; set; }



    /// <summary>
    /// 1-معمولی
    /// 2-موجودی اول دوره
    /// 3-امانی از همکار
    /// 4-خرید امانی
    /// 5-اموال
    /// </summary>
    [ForeignKey("StorehouseReceiptType")]
    public Guid StorehouseReceiptTypeId { get; set; }
    public clsBaseInfo StoreHouseReceiptType { get; set; }




    /// <summary>
    /// شماره سند حسابداری
    /// Doument Number When Confirmed create a document with this Document Number
    /// </summary>
    public long? DocumentNumber { get; set; }




    public bool? Confirm { get; set; }

    public bool IsTemp { get; set; }



    /// <summary>
    /// شماره پیگیری رسید
    /// </summary>
    public string? NumOfDoc { get; set; }




    /// <summary>
    /// جمع کل محصولات حواله انبار
    /// </summary>
    /// 
    public long? CountOfProductModel { get; set; }




    [Column(TypeName = "decimal(18, 3)")]
    public decimal? AllPrice { get; set; }




    /// <summary>
    /// در صورتی که برای فاکتور ارزی غیر از ارز جاری سیستم تعیین گردد، طبق جدول نرخ تبدیل، 
    /// مبلغ را حساب نموده و در این فیلد درج مینماییم
    /// </summary>

    [Column(TypeName = "decimal(18, 3)")]
    public decimal? AllPriceInBaseCurrency { get; set; }



    public long review { get; set; }
    public virtual ICollection<clsStoreHouseReceiptHistoryProductModelSHRReview> StoreHouseReceiptHistoryProductModelSHRReviews { get; set; }
    public virtual ICollection<clsStoreHouseReceiptHistoryChequePaperReview> StoreHouseReceiptHistoryChequePaperReviews { get; set; }
    public virtual ICollection<clsStoreHouseReceiptHistoryPayingTypeMixedChequePaperReview> StoreHouseReceiptHistoryPayingTypeMixedChequePaperReviews { get; set; }
}