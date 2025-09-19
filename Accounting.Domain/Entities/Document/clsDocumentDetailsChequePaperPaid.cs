using Accounting.Domain.Entities.BankAndCheque;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Document;

[Table("tblDocumentDetailsChequePaperPaid")]
public class clsDocumentDetailsChequePaperPaid : clsBaseEntity
{
    [ForeignKey("ChequePaper")]
    public Guid ChequePaperId { get; set; }
    public clsChequePaper ChequePaper { get; set; }
    [ForeignKey("DocumentDetails")]
    public Guid DocumentDetailsId { get; set; }
    public clsDocumentDetails DocumentDetails { get; set; }


    [Column(TypeName = "decimal(18, 3)")]
    public decimal Value { get; set; }


    [Column(TypeName = "decimal(24, 12)")]
    public decimal ValueInBaseCurrency { get; set; }


    public DateTime IssuanceDate { get; set; }//تاریخ صدور
    public DateTime DueDate { get; set; }//تاریخ سررسید
    public bool IsChequeOfDay { get; set; }
    //موقع درج  چه ریویو ای در جزییات سند فعال بوده است
    //بعدا برای تاریخچه مورد نیاز است
    //توسط این فیلد مشخص میشود که جزییات سند فعال در موقع درج این رکورد کدام بوده است
    public long DocumentDetailsReviewNumber { get; set; }
}