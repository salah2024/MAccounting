using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Document;

/// <summary>
/// در این مشخص میگردد که در زمانیکه سند ویرایش میشود 
/// کدام جزییات سند در آن لحظه فعال بوده و از آنها استفاده نموده است
/// که در موقع استفاده از تاریخچه سند، مشخص باشد کدام جزییات سند فهال بوده است در آن موقع
/// </summary>
[Table("tblDocumentHistoryDocumentDetailsReview")]
public class clsDocumentHistoryDocumentDetailsReview:clsBaseEntity
{
    [ForeignKey("DocumentHistory")]
    public Guid DocumentHistoryId { get; set; }
    public clsDocumentHistory DocumentHistory { get; set; }
    [ForeignKey("DocumentDetails")]
    public Guid DocumentDetailsId { get; set; }
    public clsDocumentDetails DocumentDetails { get; set; }
    public long DocumentDetailsReviewNumber { get; set; }
}
