using Accounting.Domain.Entities.BankAndCheque;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.SellFactor;

[Table("tblSellFactorPayingTypeMixedChequePaperHistory", Schema = "dbo")]
public class clsSellFactorPayingTypeMixedChequePaperHistory : clsBaseEntity
{
    [ForeignKey("SellFactorPayingTypeMixedChequePaper")]
    public Guid SellFactorPayingTypeMixedChequePaperId { get; set; }
    public clsSellFactorPayingTypeMixedChequePaper SellFactorPayingTypeMixedChequePaper { get; set; }
    [ForeignKey("SellFactor")]
    public Guid SellFactorId { get; set; }
    public clsSellFactor SellFactor { get; set; }
    public string BackNumber { get; set; }
    public string SerialNumber { get; set; }
    [ForeignKey("UserInfo")]
    public Guid UserId { get; set; }
    public clsUserInfo UserInfo { get; set; }
    public string OwnerCheque { get; set; }
    [ForeignKey("Bank")]
    public Guid BankId { get; set; }
    public clsBank Bank { get; set; }
    public string BranchName { get; set; }
    public string AccountNum { get; set; }
    [Column(TypeName = "decimal(18, 2)")]
    public decimal Value { get; set; }
    public DateTime IssuanceDate { get; set; }//تاریخ صدور
    public DateTime DueDate { get; set; }//تاریخ سررسید
    public string? Description { get; set; }
    public long review { get; set; }

    //موقع درج،  چه ریویو ای در فاکتور فروش فعال بوده است
    //بعدا برای تاریخچه مورد نیاز است
    //توسط این فیلد مشخص میشود که فاکتور فروش فعال در موقع درج این رکورد کدام بوده است
    public long SellFactorReviewNumber { get; set; }
}
