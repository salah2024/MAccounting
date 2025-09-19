using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;
using static Accounting.Domain.Entities.Commons.Enums.clsFactorEnum;

namespace Accounting.Domain.Entities.Product;

[Table("tblProductModelStockHistory")]
public class clsProductModelStockHistory : clsBaseEntity
{
    [ForeignKey("ProductModelStock")]
    public Guid ProductModelStockId { get; set; }

    public clsProductModelStock ProductModelStock { get; set; } = null!;

    /// <summary>
    /// 1-Buy
    /// 2-Sell
    /// 3-Return-Sell
    /// </summary>
    public ProductModelStockBuySellType Type { get; set; }
    public long Count { get; set; }
    public bool Confirm { get; set; }
    /// <summary>
    /// منبع درج 
    /// فاکتور خرید یا فاکتور فروش
    /// جهت بررسی اینکه رکورد با تعدادی که قبلا درج شده است مجددا درج نگردد
    /// </summary>
    public Guid? SourceId { get; set; }

    /// <summary>
    /// قیمت خرید
    /// </summary>
    [Column(TypeName = "decimal(18, 3)")]
    public decimal BuyPrice { get; set; }


    /// <summary>
    /// در صورتی که برای فاکتور ارزی غیر از ارز جاری سیستم تعیین گردد، طبق جدول نرخ تبدیل، 
    /// مبلغ را حساب نموده و بر مبنای ارز جاری سیستم در این فیلد درج مینماییم
    /// </summary>

    [Column(TypeName = "decimal(24, 12)")]
    public decimal BuyPriceInBaseCurrency { get; set; }

    /// <summary>
    /// قیمت فروش
    /// </summary>
    [Column(TypeName = "decimal(18, 3)")]
    public decimal SellPrice { get; set; }


    /// <summary>
    /// در صورتی که برای فاکتور ارزی غیر از ارز جاری سیستم تعیین گردد، طبق جدول نرخ تبدیل، 
    /// مبلغ را حساب نموده و بر مبنای ارز جاری سیستم در این فیلد درج مینماییم
    /// </summary>

    [Column(TypeName = "decimal(24, 12)")]
    public decimal SellPriceInBaseCurrency { get; set; }
}