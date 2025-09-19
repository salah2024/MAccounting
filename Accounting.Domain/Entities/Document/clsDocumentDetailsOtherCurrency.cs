using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Document;

[Table("tblDocumentDetailsOtherCurrency")]
public class clsDocumentDetailsOtherCurrency:clsBaseEntity
{
    [ForeignKey("DocumentDetails")]
    public Guid DocumentDetailsId { get; set; }
    public clsDocumentDetails DocumentDetails { get; set; }
    [ForeignKey("CurrencyType")]
    public Guid? CurrencyTypeId { get; set; }
    public clsBaseInfo CurrencyType { get; set; }
    //موقع درج  چه ریویو ای در جزییات سند فعال بوده است
    //بعدا برای تاریخچه مورد نیاز است
    //توسط این فیلد مشخص میشود که جزییات سند فعال در موقع درج این رکورد کدام بوده است
    public long DocumentDetailsReviewNumber { get; set; }

}