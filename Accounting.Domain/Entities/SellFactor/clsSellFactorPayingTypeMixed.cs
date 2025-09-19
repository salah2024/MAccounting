using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.SellFactor;

[Table("tblSellFactorPayingTypeMixed")]
public class clsSellFactorPayingTypeMixed:clsBaseEntity
{
    [ForeignKey("SellFactor")]
    public Guid SellFactorId { get; set; }
    public clsSellFactor SellFactor { get; set; }
    [ForeignKey("PayingType")]
    public Guid PayingTypeId { get; set; }
    public clsBaseInfo PayingType { get; set; }



    [Column(TypeName = "decimal(18, 3)")]
    public decimal ValuePrice { get; set; }




    [Column(TypeName = "decimal(24, 12)")]
    public decimal ValuePriceInBaseCurrency { get; set; }



    /// <summary>
    /// شماره پیگیری رسید
    /// </summary>
    public string? NumOfDoc { get; set; }
    //موقع درج،  چه ریویو ای در فاکتور فروش فعال بوده است
    //بعدا برای تاریخچه مورد نیاز است
    //توسط این فیلد مشخص میشود که فاکتور فروش فعال در موقع درج این رکورد کدام بوده است
    public long SellFactorReviewNumber { get; set; }

    public virtual ICollection<clsSellFactorPayingTypeMixedChequePaper> SellFactorPayingTypeMixedChequePapers { get; set; }
    public virtual ICollection<clsSellFactorPayingTypeMixedDocsMedia> SellFactorPayingTypeMixedDocses { get; set; }
    public virtual ICollection<clsAccountingHeadSellFactorPayingTypeMixed> AccountingHeadSellFactorPayingTypeMixeds { get; set; }
}