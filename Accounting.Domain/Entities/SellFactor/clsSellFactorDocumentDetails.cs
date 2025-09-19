using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Document;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.SellFactor;

[Table("tblSellFactorDocumentDetails")]
public class clsSellFactorDocumentDetails:clsBaseEntity
{
    [ForeignKey("SellFactor")]
    public Guid SellFactorId { get; set; }
    public clsSellFactor SellFactor { get; set; }
    [ForeignKey("DocumentDetails")]
    public Guid DocumentDetailsId { get; set; }
    public clsDocumentDetails DocumentDetails { get; set; }
    //موقع درج،  چه ریویو ای در فاکتور فروش فعال بوده است
    //بعدا برای تاریخچه مورد نیاز است
    //توسط این فیلد مشخص میشود که فاکتور فروش فعال در موقع درج این رکورد کدام بوده است
    public long SellFactorReviewNumber { get; set; }
}