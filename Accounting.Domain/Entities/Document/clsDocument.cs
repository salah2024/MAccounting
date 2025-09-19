using System.ComponentModel.DataAnnotations;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.Commons.Enums;

namespace Accounting.Domain.Entities.Document;


[Table("tblDocument")]
public class clsDocument : clsBaseEntity
{
    public long Number { get; set; }
    public DateTime Date { get; set; }
    public string? Comment { get; set; }
    /// <summary>
    /// 1-Opening----افتتاحیه
    /// 2-Normal-----عادی
    /// 3-Referred-----حواله (فاکتور)
    /// </summary>
    [ForeignKey("BaseInfo")]
    public Guid Type { get; set; }
    public virtual clsBaseInfo BaseInfo {get;set;}
    /// <summary>
    /// آی دی مربوطه به حواله انبار یا فاکتور فروش که بعد از کلیک برروی لینک مربوطه به آن رکورد ارجاع می شود
    /// </summary>
    public Guid? RecordId { get; set; }
    /// <summary>
    /// نوع فاکتور
    /// 1= حواله انبار
    /// 2= فاکتور فروش
    /// 3= برگشت از خرید
    /// 4= برگشت از فروش
    /// </summary>
    public clsFactorEnum.FactorType? factorType { get; set; }
    /// <summary>
    /// true--->موقت
    /// false--->دائم
    /// </summary>
    public bool IsTemp { get; set; }
    public string? FactorCode { get; set; }
    public bool? IsUpdate { get; set; }
    //ورژن تغییرات را مشخص مینماید
    public long review { get; set; }

    /// <summary>
    /// آیدی سند جهان پیوند
    /// </summary>
    public int? JpDocumentId { get; set; }

    /// <summary>
    /// شماره سند جهان پیوند
    /// </summary>
    [MaxLength(20)]
    public string? JpDocumentNumber { get; set; }

    [MaxLength(1000)]
    public string? JpHashedAllData { get; set; }

    [Column(TypeName = "nvarchar(max)")]
    public string? JpAllData { get; set; }

    public virtual ICollection<clsDocumentDetails> DocumentDetailses { get; set; }
    public virtual ICollection<clsDocumentDetailsHistory> DocumentDetailsHistories { get; set; }
    public ICollection<clsDocumentOtherCurrency> DocumentOtherCurrencies { get; set; }
    public ICollection<clsDocumentHistory> DocumentHistories { get; set; }
}