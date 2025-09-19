using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.SellFactor;
using Accounting.Domain.Entities.Store.BascketFavorite;
using Accounting.Domain.Entities.StoreHouse;
using Accounting.Domain.Entities.StoreHouseReceipt;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Product;

[Table("tblProductModelStock")]
public class clsProductModelStock:clsBaseEntity
{
    [ForeignKey("ProductModel")]
    public Guid ProductModelId { get; set; }
    public clsProductModel ProductModel { get; set; }
    [ForeignKey("Storehouse")]
    public Guid StorehouseId { get; set; }
    public clsStorehouse Storehouse { get; set; }
    public DateTime? ProductDate { get; set; }
    public DateTime? ExpireDate { get; set; }



    [Column(TypeName = "decimal(18, 3)")]
    public decimal MainSellPrice { get; set; }


    /// <summary>
    /// در صورتی که برای فاکتور ارزی غیر از ارز جاری سیستم تعیین گردد، طبق جدول نرخ تبدیل، 
    /// مبلغ را حساب نموده و بر مبنای ارز جاری سیستم در این فیلد درج مینماییم
    /// </summary>
    [Column(TypeName = "decimal(24, 12)")]
    public decimal MainSellPriceInBaseCurrency { get; set; }



    [Column(TypeName = "decimal(18, 3)")]
    public decimal FIFOPrice { get; set; }


    /// <summary>
    /// در صورتی که برای فاکتور ارزی غیر از ارز جاری سیستم تعیین گردد، طبق جدول نرخ تبدیل، 
    /// مبلغ را حساب نموده و بر مبنای ارز جاری سیستم در این فیلد درج مینماییم
    /// </summary>

    [Column(TypeName = "decimal(24, 12)")]
    public decimal FIFOPriceInBaseCurrency { get; set; }



    [Column(TypeName = "decimal(18, 3)")]
    public decimal LIFOPrice { get; set; }

    /// <summary>
    /// در صورتی که برای فاکتور ارزی غیر از ارز جاری سیستم تعیین گردد، طبق جدول نرخ تبدیل، 
    /// مبلغ را حساب نموده و بر مبنای ارز جاری سیستم در این فیلد درج مینماییم
    /// </summary>
    [Column(TypeName = "decimal(24, 12)")]
    public decimal LIFOPriceInBaseCurrency { get; set; }



    [Column(TypeName = "decimal(18, 3)")]
    public decimal AVGPrice { get; set; }



    /// <summary>
    /// در صورتی که برای فاکتور ارزی غیر از ارز جاری سیستم تعیین گردد، طبق جدول نرخ تبدیل، 
    /// مبلغ را حساب نموده و بر مبنای ارز جاری سیستم در این فیلد درج مینماییم
    /// </summary>
    [Column(TypeName = "decimal(24, 12)")]
    public decimal AVGPriceInBaseCurrency { get; set; }



    [Column(TypeName = "decimal(18, 3)")]
    public decimal ManualPrice { get; set; }


    /// <summary>
    /// در صورتی که برای فاکتور ارزی غیر از ارز جاری سیستم تعیین گردد، طبق جدول نرخ تبدیل، 
    /// مبلغ را حساب نموده و بر مبنای ارز جاری سیستم در این فیلد درج مینماییم
    /// </summary>
    [Column(TypeName = "decimal(24, 12)")]
    public decimal ManualPriceInBaseCurrency { get; set; }



    [Column(TypeName = "decimal(18, 3)")]
    public decimal BuyPrice { get; set; }


    /// <summary>
    /// در صورتی که برای فاکتور ارزی غیر از ارز جاری سیستم تعیین گردد، طبق جدول نرخ تبدیل، 
    /// مبلغ را حساب نموده و بر مبنای ارز جاری سیستم در این فیلد درج مینماییم
    /// </summary>

    [Column(TypeName = "decimal(24, 12)")]
    public decimal BuyPriceInBaseCurrency { get; set; }

    public long StockCount { get; set; }

    public virtual ICollection<clsProductModelStockPropertySubProperty> ProductModelStockPropertySubProperties { get; set; }
    public virtual ICollection<clsProductModelStockHistory> ProductModelStockHistories { get; set; }
    public ICollection<clsProductModelStockStoreSellPriceHistory> ProductModelStockStoreSellPriceHistories { get; set; }
    public ICollection<clsProductModelStockSellFactor> ProductModelSellFactors { get; set; }
    public virtual ICollection<clsBascketFavoriteStoreProductModels> BascketFavoriteStoreProducts { get; set; }
    public virtual ICollection<clsSellPricesProductModelStock> SellPricesProductModelStocks { get; set; }
}