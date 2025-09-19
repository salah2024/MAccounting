using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.SellFactor;

[Table("tblSellFactorRequesterReceiver")]
public class clsSellFactorRequesterReceiver : clsBaseEntity
{
    [ForeignKey("SellFactor")]
    public Guid SellFactorId {get;set;}
    public clsSellFactor SellFactor { get; set; }
    [ForeignKey("UserRequester")]
    public Guid UserRequesterId { get; set; }
    public clsUserInfo UserRequester { get; set; }
    [ForeignKey("UserReceiver")]
    public Guid UserReceiverId { get; set; }
    public clsUserInfo UserReceiver { get; set; }
    //موقع درج،  چه ریویو ای در فاکتور فروش فعال بوده است
    //بعدا برای تاریخچه مورد نیاز است
    //توسط این فیلد مشخص میشود که فاکتور فروش فعال در موقع درج این رکورد کدام بوده است
    public long SellFactorReviewNumber { get; set; }
}