using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Cost;
using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.AccountingHead;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.SellFactor;
using System.ComponentModel.DataAnnotations;

namespace Accounting.Domain.Entities.Document;

[Table("tblDocumentDetails")]
public class clsDocumentDetails : clsBaseEntity
{
    [ForeignKey("clsDocument")]
    public Guid DocumentId { get; set; }
    public virtual clsDocument Document { get; set; }

    [ForeignKey("clsAccountingHead")]
    public Guid AccountingHeadId { get; set; }
    public virtual clsAccountingHead AccountingHead { get; set; }
    [ForeignKey("clsUserInfo")]
    public Guid? UserInfoId { get; set; }
    public virtual clsUserInfo? UserInfo { get; set; }
    [Column(TypeName = "decimal(18, 2)")]
    public decimal DebtorAmount { get; set; }
    [Column(TypeName = "decimal(18, 2)")]
    public decimal CreditorAmount { get; set; }
    public string? Description { get; set; }
    public long Order { get; set; }
    public long OrderForReport { get; set; }
    public bool? IsUpdate { get; set; }
    //ورژن تغییرات را مشخص مینماید
    public long Review { get; set; }

    /// <summary>
    /// آیدی آیتم سند جهان پیوند
    /// </summary>
    public int? JpDocumentItemId { get; set; }

    [MaxLength(1000)]
    public string? JpHashedAllData { get; set; }

    [Column(TypeName = "nvarchar(max)")]
    public string? JpAllData { get; set; }

    public clsSellFactorDocumentDetails sellFactorDocumentDetails { get; set; }
    //از کدام ورژن سند اصلی استفاده مینماید
    //public long DocumentReviewNumber { get; set; }
    public virtual clsDocumentDetailsRequiredDetailedValue DocumentDetailsRequiredDetailedValues { get; set; }
    public virtual ICollection<clsDocumentDetailsCostCenter> DocumentDetailsCostCenter { get; set; }
    public virtual ICollection<clsDocumentDetailsFilesMedia> DocumentDetailsFileMedias { get; set; }
    public ICollection<clsDocumentDetailsOtherCurrency> DocumentDetailsOtherCurrencies { get; set; }
    public ICollection<clsDocumentDetailsHistory> DocumentDetailsHistories { get; set; }
    public ICollection<clsDocumentDetailsChequePaperReceived> DocumentDetailsChequePaperReceiveds { get; set; }
    public ICollection<clsDocumentDetailsChequePaperPaid> DocumentDetailsChequePaperPaids { get; set; }
}