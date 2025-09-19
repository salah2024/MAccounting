using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Document;

[Table("tblDocumentOtherCurrency")]
public class clsDocumentOtherCurrency:clsBaseEntity
{
    [ForeignKey("Document")]
    public Guid DocumentId { get; set; }
    public clsDocument Document { get; set; }
    [ForeignKey("CurrencyType")]
    public Guid? CurrencyTypeId { get; set; }
    public clsBaseInfo CurrencyType { get; set; }
    public long DocumentReviewNumber { get; set; }
}