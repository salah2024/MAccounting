using Accounting.Domain.Entities.AccountingHead;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Document;

[Table("tblDocumentDetailsHistory")]
public class clsDocumentDetailsHistory:clsBaseEntity
{
    [ForeignKey("DocumentDetails")]
    public Guid DocumentDetailsId { get; set; }
    public clsDocumentDetails DocumentDetails { get; set; }
    [ForeignKey("Document")]
    public Guid DocumentId { get; set; }
    public clsDocument Document { get; set; }

    [ForeignKey("clsAccountingHead")]
    public Guid AccountingHeadId { get; set; }
    public  clsAccountingHead AccountingHead { get; set; }
    [ForeignKey("clsUserInfo")]
    public Guid? UserInfoId { get; set; }
    public clsUserInfo? UserInfo { get; set; }
    [Column(TypeName = "decimal(18, 2)")]
    public decimal DebtorAmount { get; set; }
    [Column(TypeName = "decimal(18, 2)")]
    public decimal CreditorAmount { get; set; }
    public string? Description { get; set; }
    public long Order { get; set; }
    public long Review { get; set; }
    //از کدام ورژن سند اصلی استفاده مینماید
    public long DocumentReviewNumber { get; set; }
}
