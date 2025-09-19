using System.ComponentModel.DataAnnotations;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Media;
using Accounting.Domain.Entities.PropertySubProperty;
using Accounting.Domain.Entities.Store.ProductModel;
using Accounting.Domain.Entities.StoreHouseReceipt;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Domain.Entities.Product;

[Table("tblProductModel")]
public class clsProductModel : clsBaseEntity
{
    public string Name { get; set; }
    public string Description { get; set; }
    public string KeyWord { get; set; }
    public string MainBarcode { get; set; }
    public string AdditionalCode { get; set; }

    /// <summary>
    /// آیدی محصول در جهان پیوند
    /// </summary>
    public int? JpProductId { get; set; }

    /// <summary>
    /// عنوان محصول در جهان پیوند
    /// </summary>
    [MaxLength(1000)]
    public string? JpProductTitle { get; set; }

    [ForeignKey("PricingType")]
    public Guid? PricingTypeId { get; set; }
    public clsBaseInfo? PricingType { get; set; }

    /// <summary>
    /// تعداد "فروش کل" این محصول
    /// </summary>
    public long TotalSales { get; set; }

    /// <summary>
    /// موجودی این محصول در تمامی انبار ها
    /// </summary>
    public int StockQuantity { get; set; }

    /// <summary>
    /// قیمت خرید این محصول
    /// </summary>
    [Precision(18, 3)]
    public decimal? BuyPrice { get; set; }



    /// <summary>
    /// نرخ سود محصول
    /// </summary>
    [Precision(18, 3)]
    public decimal? ProfitRate { get; set; }




    /// <summary>
    /// درصد یا ارز
    /// </summary>
    [ForeignKey("ProfitRateType")]
    public Guid? ProfitRateTypeId { get; set; }
    public clsBaseInfo? ProfitRateType { get; set; }



    /// <summary>
    /// قیمت فروش
    /// </summary>
    [Precision(18, 3)]
    public decimal? SellPrice { get; set; }

    [ForeignKey("Product")]
    public Guid ProductId { get; set; }
    public virtual clsProduct Product { get; set; }
    public virtual ICollection<clsProductModelOffCommission> ProductModelOffCommissions { get; set; }
    public virtual ICollection<clsProductModelUnit> ProductModelUnits { get; set; }
    //public virtual ICollection<clsProductModelSize> ProductModelSizes { get; set; }
    public virtual ICollection<clsProductModelStorehouse> ProductModelStorehouses { get; set; }
    public virtual ICollection<clsProductModelPropertySubProperty> ProductModelPropertySubProperties { get; set; }
    public virtual ICollection<clsProductModelBarcode> ProductModelBarcodes { get; set; }
    public virtual ICollection<clsProductModelStoreHouseReceipt> ProductModelStoreHouseReceipts { get; set; }
    //public virtual ICollection<clsProductModelSellFactor> ProductModelSellFactors { get; set; }
    public virtual ICollection<clsProductModelMedia> ProductModelMedias { get; set; }
    public virtual ICollection<clsProductModelReview> ProductModelReviews { get; set; }
    public virtual ICollection<clsProductModelRate> ProductModelRates { get; set; }
    public virtual ICollection<clsProductModelStock> ProductModelStocks { get; set; }
    public ICollection<clsProductModelOffInDate> ProductModelOffInDates { get; set; }
    public ICollection<clsProductModelOffInDateDetailsGiftValues> ProductModelOffInDateDetailsGiftValues { get; set; }
    public ICollection<clsProductModelTranslate> ProductModelTranslates { get; set; }
    //public virtual ICollection<clsSellPricesProductModelStock> SellPricesProductModels { get; set; }
}