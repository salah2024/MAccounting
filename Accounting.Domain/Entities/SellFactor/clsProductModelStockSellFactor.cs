using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Product;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.SellFactor;

[Table("tblProductModelStockSellFactor")]
public class clsProductModelStockSellFactor : clsBaseEntity
{
    [ForeignKey("SellFactor")]
    public Guid SellFactorId { get; set; }
    public clsSellFactor SellFactor { get; set; }



    [ForeignKey("ProductModelStock")]
    public Guid ProductModelStockId { get; set; }
    public clsProductModelStock ProductModelStock { get; set; }



    [Column(TypeName = "decimal(18, 3)")]
    public decimal Off { get; set; }
    

    /// <summary>
    /// در صورتی که برای فاکتور ارزی غیر از ارز جاری سیستم تعیین گردد، طبق جدول نرخ تبدیل، 
    /// مبلغ را حساب نموده و بر مبنای ارز جاری سیستم در این فیلد درج مینماییم
    /// </summary>
    [Column(TypeName = "decimal(24, 12)")]
    public decimal OffInBaseCurrency { get; set; }
    
    //تخفیف محاسبه شده
    //در صورتی که تخفیف درصد باشد، بنا به اینکه اول مالیات محاسبه شود بعد تخفیف کسر شود، و یا بالعکس، مقداری متفاوت بدست میاید
    //پس بایستی مقدار محاسبه شده را در موقع درج طبق تنظیمات سیستم ثبت نمود
    [Column(TypeName = "decimal(18, 3)")]
    public decimal OffCalculated { get; set; }


    //تخفیف محاسبه شده در ارز پایه سیستم
    [Column(TypeName = "decimal(24, 12)")]
    public decimal OffCalculatedInBaseCurrency { get; set; }


    [ForeignKey("OffType")]
    public Guid? OffTypeId { get; set; }
    public clsBaseInfo? OffType { get; set; }



    [Column(TypeName = "decimal(18, 3)")]
    public decimal OffOnCircular { get; set; }



    /// <summary>
    /// در صورتی که برای فاکتور ارزی غیر از ارز جاری سیستم تعیین گردد، طبق جدول نرخ تبدیل، 
    /// مبلغ را حساب نموده و بر مبنای ارز جاری سیستم در این فیلد درج مینماییم
    /// </summary>
    [Column(TypeName = "decimal(24, 12)")]
    public decimal OffOnCircularInBaseCurrency { get; set; }



    [ForeignKey("OffTypeOnCircular")]
    public Guid? OffTypeOnCircularId { get; set; }
    public clsBaseInfo? OffTypeOnCircular { get; set; }



    [Column(TypeName = "decimal(18, 3)")]
    public decimal SellPrice { get; set; }


    /// <summary>
    /// در صورتی که برای فاکتور ارزی غیر از ارز جاری سیستم تعیین گردد، طبق جدول نرخ تبدیل، 
    /// مبلغ را حساب نموده و بر مبنای ارز جاری سیستم در این فیلد درج مینماییم
    /// </summary>
    [Column(TypeName = "decimal(24, 12)")]
    public decimal SellPriceInBaseCurrency { get; set; }



    [Column(TypeName = "decimal(18, 3)")]
    public decimal AllPrice { get; set; }



    [Column(TypeName = "decimal(24, 12)")]
    public decimal AllPriceInBaseCurrency { get; set; }


    [Column(TypeName = "decimal(18, 3)")]
    public decimal VisitorPoorsant { get; set; }



    /// <summary>
    /// در صورتی که برای فاکتور ارزی غیر از ارز جاری سیستم تعیین گردد، طبق جدول نرخ تبدیل، 
    /// مبلغ را حساب نموده و بر مبنای ارز جاری سیستم در این فیلد درج مینماییم
    /// </summary>
    [Column(TypeName = "decimal(24, 12)")]
    public decimal VisitorPoorsantInBaseCurrency { get; set; }



    [ForeignKey("VisitorPoorsantType")]
    public Guid? VisitorPoorsantTypeId { get; set; }
    public clsBaseInfo? VisitorPoorsantType { get; set; }



    public long Count { get; set; }



    //[ForeignKey("Storehouse")]
    //public Guid StorehouseId { get; set; }
    //public clsStorehouse Storehouse { get; set; }
    //public DateTime? ProductionDate { get; set; }
    //public DateTime? ExpireDate { get; set; }
    public bool HasTaxAndToll { get; set; }


    //مالیات محاسبه شده
    //در صورتی که مالیات درصد باشد، بنا به اینکه اول مالیات محاسبه شود بعد تخفیف کسر شود، و یا بالعکس، مقداری متفاوت بدست میاید
    //پس بایستی مقدار محاسبه شده را در موقع درج طبق تنظیمات سیستم ثبت نمود
    [Column(TypeName = "decimal(18, 3)")]
    public decimal TaxAndTollCalculated { get; set; }


    //مالیات محاسبه شده در ارز پایه
    [Column(TypeName = "decimal(24, 12)")]
    public decimal TaxAndTollCalculatedInBaseCurrency { get; set; }

    [Column(TypeName = "decimal(18, 3)")]
    public decimal Profit { get; set; }



    [Column(TypeName = "decimal(24, 12)")]
    public decimal ProfitInBaseCurrency { get; set; }


    public bool? IsUpdate { get; set; }

    public long review { get; set; }

    public bool? Confirm { get; set; }

    [NotMapped]
    public bool? IsWaste { get; set; }

    //public long SellFactorReviewNumber { get; set; }

    /// <summary>
    /// آیدی آیتم فاکتور فروش جهان پیوند
    /// </summary>
    public int? JpSellFactorItemId { get; set; }

    [MaxLength(1000)]
    public string? JpHashedAllData { get; set; }

    [Column(TypeName = "nvarchar(max)")]
    public string? JpAllData { get; set; }

    public ICollection<clsProductModelStockSellFactorHistory> ProductModelStockSellFactorHistories { get; set; }
    public ICollection<clsProductModelStockSellFactorReturn> ProductModelStockSellFactorReturns { get; set; }
    //public ICollection<clsProductModelSellFactorPropertySubProperty> ProductModelSellFactorPropertySubProperties { get; set; }
}