using Accounting.Domain.Entities.BankAndCheque;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Document;

[Table("tblDocumentDetailsChequePaperReceived")]
public class clsDocumentDetailsChequePaperReceived : clsBaseEntity
{
    [ForeignKey("DocumentDetails")]
    public Guid DocumentDetailsId { get; set; }
    public clsDocumentDetails DocumentDetails { get; set; }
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


    [Column(TypeName = "decimal(18, 3)")]
    public decimal Value { get; set; }


    [Column(TypeName = "decimal(24, 12)")]
    public decimal ValueInBaseCurrency { get; set; }


    public DateTime IssuanceDate { get; set; }//تاریخ صدور
    public DateTime DueDate { get; set; }//تاریخ سررسید
    public string? Description { get; set; }
    //موقع درج  چه ریویو ای در جزییات سند فعال بوده است
    //بعدا برای تاریخچه مورد نیاز است
    //توسط این فیلد مشخص میشود که جزییات سند فعال در موقع درج این رکورد کدام بوده است
    public long DocumentDetailsReviewNumber { get; set; }

}
