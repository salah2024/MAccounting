using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Document;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.SellFactor;

[Table("tblSellFactorReturnDocumentDetails")]
public class clsSellFactorReturnDocumentDetails:clsBaseEntity
{
    [ForeignKey("SellFactorReturn")]
    public Guid SellFactorReturnId { get; set; }
    public clsSellFactorReturn SellFactorReturn { get; set; }
    [ForeignKey("DocumentDetails")]
    public Guid DocumentDetailsId { get; set; }
    public clsDocumentDetails DocumentDetails { get; set; }
    //موقع درج،  چه ریویو ای در فاکتور برگشت از فروش فعال بوده است
    //بعدا برای تاریخچه مورد نیاز است
    //توسط این فیلد مشخص میشود که فاکتور برگشت از فروش فعال در موقع درج این رکورد کدام بوده است
    public long SellFactorReturnReviewNumber { get; set; }
}
