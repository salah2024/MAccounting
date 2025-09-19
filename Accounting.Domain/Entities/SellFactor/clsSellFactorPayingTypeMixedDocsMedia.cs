using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Media;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.SellFactor;

[Table("tblSellFactorPayingTypeMixedDocsMedia",Schema = "dbo")]
public class clsSellFactorPayingTypeMixedDocsMedia:clsBaseEntity
{
    public string DocName { get; set; }
    [Column(TypeName = "decimal(18, 2)")]
    public decimal DocNum { get; set; }
    public DateTime DocDate { get; set; }
    [ForeignKey("Media")]
    public Guid MediaId { get; set; }
    public clsMedia Media { get; set; }
    [ForeignKey("SellFactorPayingTypeMixed")]
    public Guid SellFactorPayingTypeMixedId { get; set; }
    public clsSellFactorPayingTypeMixed SellFactorPayingTypeMixed { get; set; }
    public int Order { get; set; }
    //موقع درج،  چه ریویو ای در فاکتور فروش فعال بوده است
    //بعدا برای تاریخچه مورد نیاز است
    //توسط این فیلد مشخص میشود که فاکتور فروش فعال در موقع درج این رکورد کدام بوده است
    public long SellFactorReviewNumber { get; set; }

}