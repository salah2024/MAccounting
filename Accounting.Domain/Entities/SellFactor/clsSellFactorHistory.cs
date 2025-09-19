using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.PlaceManagement;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.SellFactor;

[Table("tblSellFactorHistory")]
public class clsSellFactorHistory:clsBaseEntity
{
    [ForeignKey("sellFactor")]
    public Guid SellFactorId { get; set; }
    public clsSellFactor sellFactor { get; set; }



    public string Code { get; set; }


    public DateTime RecieptDate { get; set; }



    [ForeignKey("UserBuyer")]
    public Guid? BuyerId { get; set; }
    public clsUserInfo? UserBuyer { get; set; }




    [ForeignKey("CustomerPlaceInfo")]
    public Guid? CustomerPlaceInfoId { get; set; }
    public clsCustomerPlaceInfo? CustomerPlaceInfo { get; set; }




    public bool PayingStatus { get; set; } = false;



    public DateTime? PayingDate { get; set; }



    public string? Description { get; set; }



    [Column(TypeName = "decimal(18, 3)")]
    public decimal OffOnSellFactor { get; set; }




    /// <summary>
    /// در صورتی که برای فاکتور ارزی غیر از ارز جاری سیستم تعیین گردد، طبق جدول نرخ تبدیل، 
    /// مبلغ را حساب نموده و بر مبنای ارز جاری سیستم در این فیلد درج مینماییم
    /// </summary>
    [Column(TypeName = "decimal(18, 3)")]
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
    [Column(TypeName = "decimal(8, 3)")]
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
    [Column(TypeName = "decimal(18, 3)")]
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
    [Column(TypeName = "decimal(18, 3)")]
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



    public bool? Confirm { get; set; }


    public bool IsTemp { get; set; }


    public long review { get; set; }


    public virtual ICollection<clsSellFactorHistoryProductModelStockSellFactorReview> SellFactorHistoryProductModelStockSellFactorReviews { get; set; }
    public virtual ICollection<clsSellFactorHistoryChequePaperReview> SellFactorHistoryChequePaperReviews { get; set; }
    public virtual ICollection<clsSellFactorHistoryPayingTypeMixedChequePaperReview> SellFactorHistoryPayingTypeMixedChequePaperReviews { get; set; }
    
}