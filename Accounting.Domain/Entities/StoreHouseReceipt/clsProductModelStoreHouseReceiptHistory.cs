using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Product;
using Accounting.Domain.Entities.StoreHouse;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.StoreHouseReceipt;

[Table("tblProductModelStoreHouseReceiptHistory")]
public class clsProductModelStoreHouseReceiptHistory:clsBaseEntity
{
    [ForeignKey("ProductModelStoreHouseReceipt")]
    public Guid ProductModelStoreHouseReceiptId { get;set; }
    public clsProductModelStoreHouseReceipt ProductModelStoreHouseReceipt { get;set; }



    [ForeignKey("ProductModel")]
    public Guid ProductModelId { get; set; }
    public virtual clsProductModel ProductModel { get; set; }



    [ForeignKey("StoreHouseReceipt")]
    public Guid StoreHouseReceiptId { get; set; }
    public virtual clsStoreHouseReceipt StoreHouseReceipt { get; set; }



    public DateTime? ProductionDate { get; set; }


    public DateTime? ExpireDate { get; set; }


    public DateTime EnterDate { get; set; }


    [Column(TypeName = "decimal(18, 3)")]
    public decimal BuyPrice { get; set; }


    /// <summary>
    /// در صورتی که برای فاکتور ارزی غیر از ارز جاری سیستم تعیین گردد، طبق جدول نرخ تبدیل، 
    /// مبلغ را حساب نموده و بر مبنای ارز جاری سیستم در این فیلد درج مینماییم
    /// </summary>

    [Column(TypeName = "decimal(24, 12)")]
    public decimal BuyPriceInBaseCurrency { get; set; }



    [Column(TypeName = "decimal(18, 3)")]
    public decimal MainSellPrice { get; set; }




    /// <summary>
    /// در صورتی که برای فاکتور ارزی غیر از ارز جاری سیستم تعیین گردد، طبق جدول نرخ تبدیل، 
    /// مبلغ را حساب نموده و بر مبنای ارز جاری سیستم در این فیلد درج مینماییم
    /// </summary>

    [Column(TypeName = "decimal(24, 12)")]
    public decimal MainSellPriceInBaseCurrency { get; set; }





    [Column(TypeName = "decimal(18, 3)")]
    public decimal? CarryPrice { get; set; }


    /// <summary>
    /// در صورتی که برای فاکتور ارزی غیر از ارز جاری سیستم تعیین گردد، طبق جدول نرخ تبدیل، 
    /// مبلغ را حساب نموده و بر مبنای ارز جاری سیستم در این فیلد درج مینماییم
    /// </summary>

    [Column(TypeName = "decimal(24, 12)")]
    public decimal? CarryPriceInBaseCurrency { get; set; }





    [Precision(18, 6)]
    public decimal Off { get; set; }


    /// <summary>
    /// در صورتی که برای فاکتور ارزی غیر از ارز جاری سیستم تعیین گردد، طبق جدول نرخ تبدیل، 
    /// مبلغ را حساب نموده و بر مبنای ارز جاری سیستم در این فیلد درج مینماییم
    /// </summary>

    [Precision(24, 12)]
    public decimal OffInBaseCurrency { get; set; }


    [Column(TypeName = "decimal(18, 3)")]
    public decimal OffCalculated { get; set; }



    [Column(TypeName = "decimal(24, 12)")]
    public decimal OffCalculatedInBaseCurrency { get; set; }



    [ForeignKey("OffType")]
    public Guid OffTypeId { get; set; }
    public virtual clsBaseInfo OffType { get; set; }



    public bool HasTaxAndToll { get; set; } = false;



    [Precision(24, 12)]
    public decimal? TaxValue { get; set; }



    /// <summary>
    /// در صورتی که برای فاکتور ارزی غیر از ارز جاری سیستم تعیین گردد، طبق جدول نرخ تبدیل، 
    /// مبلغ را حساب نموده و بر مبنای ارز جاری سیستم در این فیلد درج مینماییم
    /// </summary>

    [Precision(24, 12)]
    public decimal? TaxValueInBaseCurrency { get; set; }



    [Precision(24, 12)]
    public decimal? TollValue { get; set; }


    /// <summary>
    /// در صورتی که برای فاکتور ارزی غیر از ارز جاری سیستم تعیین گردد، طبق جدول نرخ تبدیل، 
    /// مبلغ را حساب نموده و بر مبنای ارز جاری سیستم در این فیلد درج مینماییم
    /// </summary>

    [Precision(24, 12)]
    public decimal? TollValueInBaseCurrency { get; set; }



    [ForeignKey("TaxAndTollType")]
    public Guid? TaxAndTollTypeId { get; set; }
    public clsBaseInfo? TaxAndTollType { get; set; }


    //مالیات محاسبه شده
    //در صورتی که مالیات درصد باشد، بنا به اینکه اول مالیات محاسبه شود بعد تخفیف کسر شود، و یا بالعکس، مقداری متفاوت بدست میاید
    //پس بایستی مقدار محاسبه شده را در موقع درج طبق تنظیمات سیستم ثبت نمود
    [Column(TypeName = "decimal(18, 3)")]
    public decimal TaxAndTollCalculated { get; set; }



    [Column(TypeName = "decimal(24, 12)")]
    public decimal TaxAndTollCalculatedInBaseCurrency { get; set; }


    /// <summary>
    /// سری ساخت
    /// </summary>
    public string? BN { get; set; }



    [ForeignKey("storehouse")]
    public Guid StorehouseId { get; set; }
    public clsStorehouse storehouse { get; set; }



    public long AllCount { get; set; }




    [Column(TypeName = "decimal(18, 3)")]
    public decimal? AllPrice { get; set; }





    /// <summary>
    /// در صورتی که برای فاکتور ارزی غیر از ارز جاری سیستم تعیین گردد، طبق جدول نرخ تبدیل، 
    /// مبلغ را حساب نموده و بر مبنای ارز جاری سیستم در این فیلد درج مینماییم
    /// </summary>

    [Column(TypeName = "decimal(24, 12)")]
    public decimal? AllPriceInBaseCurrency { get; set; }



    public long review { get; set; }



    public long StoreHouseReceiptReviewNumber { get; set; }
}