using System.ComponentModel.DataAnnotations;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.PlaceManagement;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Accounting.Domain.Entities.SellFactor;

/// <summary>
/// فاکتور فروش
/// </summary>
[Table("tblSellFactor")]
public class clsSellFactor : clsBaseEntity
{
    public string Code { get; set; }


    public DateTime RecieptDate { get; set; }


    [ForeignKey("UserBuyer")]
    public Guid? BuyerId { get; set; }
    public clsUserInfo? UserBuyer { get; set; }


    public bool PayingStatus { get; set; } = false;


    public DateTime? PayingDate { get; set; }


    public string? Description { get; set; }


    [Column(TypeName = "decimal(18, 3)")]
    public decimal OffOnSellFactor { get; set; }



    /// <summary>
    /// در صورتی که برای فاکتور ارزی غیر از ارز جاری سیستم تعیین گردد، طبق جدول نرخ تبدیل، 
    /// مبلغ را حساب نموده و بر مبنای ارز جاری سیستم در این فیلد درج مینماییم
    /// </summary>
    [Column(TypeName = "decimal(24, 12)")]
    public decimal OffOnSellFactorInBaseCurrency { get; set; }



    [ForeignKey("OffOnSellFactorType")]
    public Guid OffOnSellFactorTypeId { get; set; }
    public clsBaseInfo OffOnSellFactorType { get; set; }



    [Column(TypeName = "decimal(18, 3)")]
    public decimal OffSellFactorOnCircular { get; set; }




    /// <summary>
    /// در صورتی که برای فاکتور ارزی غیر از ارز جاری سیستم تعیین گردد، طبق جدول نرخ تبدیل، 
    /// مبلغ را حساب نموده و بر مبنای ارز جاری سیستم در این فیلد درج مینماییم
    /// </summary>
    [Column(TypeName = "decimal(24, 12)")]
    public decimal OffSellFactorOnCircularInBaseCurrency { get; set; }




    [ForeignKey("OffTypeSellFactorOnCircular")]
    public Guid? OffTypeSellFactorOnCircularId { get; set; }
    public clsBaseInfo? OffTypeSellFactorOnCircular { get; set; }




    [ForeignKey("SellFactorPayingType")]
    public Guid SellFactorPayingTypeId { get; set; }
    public clsBaseInfo SellFactorPayingType { get; set; }



    /// <summary>
    /// هزینه حمل بر عهده فروشنده
    /// </summary>
    public bool IsCarryPriceByOur { get; set; }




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
    /// مبلغ را حساب نموده و بر مبنای ارز جاری سیستم در این فیلد درج مینماییم
    /// </summary>
    [Column(TypeName = "decimal(24, 12)")]
    public decimal? CarryPriceInBaseCurrency { get; set; }



    //public string? NumOfDoc { get; set; }
    /// <summary>
    /// 1-معمولی
    /// 2-مصرف داخلی
    /// 3-امانی به همکار
    /// 4-امانی به نماینده
    /// 5-فروش امانی
    /// 6-اموال
    /// </summary>
    [ForeignKey("SellFactorType")]
    public Guid SellFactorTypeId { get; set; }
    public clsBaseInfo SellFactorType { get; set; }



    /// <summary>
    /// شماره سند حسابداری
    /// Doument Number When Confirmed create a document with this Document Number
    /// </summary>
    public long? DocumentNumber { get; set; }



    /// <summary>
    /// شماره پیگیری رسید
    /// </summary>
    public string? NumOfDoc { get; set; }



    [Column(TypeName = "decimal(18, 3)")]
    public decimal? AllPrice { get; set; }




    /// <summary>
    /// در صورتی که برای فاکتور ارزی غیر از ارز جاری سیستم تعیین گردد، طبق جدول نرخ تبدیل، 
    /// مبلغ را حساب نموده و بر مبنای ارز جاری سیستم در این فیلد درج مینماییم
    /// </summary>
    [Column(TypeName = "decimal(24, 12)")]
    public decimal? AllPriceInBaseCurrency { get; set; }




    public long AllCount { get; set; }



    /// <summary>
    /// 1- From Inner Website
    /// 2- From Tablet
    /// 3- From Store Website
    /// </summary>
    [ForeignKey("SourceRequest")]
    public Guid SourceRequestId { get; set; }
    public clsBaseInfo SourceRequest { get; set; }



    /// <summary>
    /// ویزیتور فاکتور فروش
    /// ممکن است ویزیتور نداشته باشد
    /// </summary>
    [ForeignKey("Visitor")]
    public Guid? VisitorId { get; set; }
    public clsUserInfo? Visitor { get; set; }


    [Column(TypeName = "decimal(18, 3)")]
    public decimal AllProfit { get; set; }



    [Column(TypeName = "decimal(24, 12)")]
    public decimal AllProfitInBaseCurrency { get; set; }


    public bool? Confirm { get; set; }

    public bool IsTemp { get; set; }

    public bool? IsUpdate { get; set; }

    public long review { get; set; }


    /// <summary>
    /// محاسبه مالیات در فاکتور، بعد از اعمال تخفیف باشد؟
    /// </summary>
    public bool? TCFAD { get; set; }



    /// <summary>
    /// در صورتی که فاکتور رسمی باشد ترو در غیر اینصورت فالس میباشد
    /// </summary>
    public bool? IsFormal { get; set; }



    /// <summary>
    /// فاکتور برای چه مغازه ایی صادر شده است
    /// مشتری مغازه نداشته باشد این مورد نال است
    /// </summary>
    [ForeignKey("CustomerPlaceInfo")]
    public Guid? CustomerPlaceInfoId { get; set; }




    /// <summary>
    /// آیدی فاکتور فروش در جهان پیوند
    /// </summary>
    public int? JpSellFactorId { get; set; }




    /// <summary>
    /// شماره فاکتور فروش در جهان پیوند
    /// </summary>
    [MaxLength(20)]
    public string? JpSellFactorNumber { get; set; }


    [MaxLength(1000)]
    public string? JpHashedAllData { get; set; }

    [Column(TypeName = "nvarchar(max)")]
    public string? JpAllData { get; set; }

    public clsCustomerPlaceInfo? CustomerPlaceInfo { get; set; }



    public ICollection<clsProductModelStockSellFactor> ProductModelSellFactors { get; set; } = new List<clsProductModelStockSellFactor>();
    public ICollection<clsSellFactorOtherCurrency> SellFactorOtherCurrencies { get; set; }
    //public virtual clsSellFactorVisitor SellFactorVisitor { get; set; }
    public virtual clsSellFactorRequesterReceiver SellFactorRequesterReceiver { get; set; }
    public virtual ICollection<clsSellFactorPayingTypeMixed> SellFactorPayingTypeMixeds { get; set; }
    public virtual ICollection<clsSellFactorPaied> SellFactorPaied { get; set; }
    public virtual ICollection<clsSellFactorDocsMedia> SellFactorDocsMedias { get; set; }
    public virtual ICollection<clsReceiveAddress> ReceiveAddress { get; set; }
    public virtual ICollection<clsSellFactorChequePaper> SellFactorChequePapers { get; set; }
    public virtual ICollection<clsAccountingHeadSellFactor> AccountingHeadSellFactors { get; set; }
    public virtual ICollection<clsSellFactorHistory> SellFactorHistories { get; set; }
}