using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Document;

namespace Accounting.Domain.Entities.Cost;

[Table("tblDocumentDetailsCostCenter")]
public class clsDocumentDetailsCostCenter:clsBaseEntity
{
    [ForeignKey("DocumentDetails")]
    public Guid DocumentDetailsId { get; set; }
    [ForeignKey("CostCenter")]
    public Guid CostCenterId { get; set; }
    public long DocumentDetailsReviewNumber { get; set; }
    public clsDocumentDetails DocumentDetails { get; set; }
    public clsCostCenter CostCenter { get; set; }
}