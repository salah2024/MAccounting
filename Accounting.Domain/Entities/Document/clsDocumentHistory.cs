using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;
using static Accounting.Domain.Entities.Commons.Enums.clsFactorEnum;

namespace Accounting.Domain.Entities.Document;

[Table("tblDocumentHistory")]
public class clsDocumentHistory: clsBaseEntity
{
    [ForeignKey("Document")]
    public Guid DocumentId { get; set; }
    public clsDocument Document { get; set; }
    public DateTime Date { get; set; }
    public string? Comment { get; set; }
    /// <summary>
    /// 1-Opening----افتتاحیه
    /// 2-Normal-----عادی
    /// 3-Referred-----حواله (فاکتور)
    /// </summary>
    [ForeignKey("BaseInfo")]
    public Guid Type { get; set; }
    public virtual clsBaseInfo BaseInfo { get; set; }
    /// <summary>
    /// آی دی مربوطه به حواله انبار یا فاکتور فروش که بعد از کلیک برروی لینک مربوطه به آن رکورد ارجاع می شود
    /// </summary>
    public Guid? RecordId { get; set; }
    public long review { get; set; }
    /// <summary>
    /// نوع فاکتور
    /// 1= حواله انبار
    /// 2= فاکتور فروش
    /// </summary>
    public FactorType? factorType { get; set; }

    public ICollection<clsDocumentHistoryDocumentDetailsReview> DocumentHistoryDocumentDetailsReviews { get; set; }

}
