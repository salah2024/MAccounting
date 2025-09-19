using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Document;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.SellFactor;

[Table("tblSellFactorPaied")]
public class clsSellFactorPaied : clsBaseEntity
{
    [ForeignKey("SellFactor")]
    public Guid SellFactorId { get; set; }
    public clsSellFactor SellFactor { get; set; }
    [ForeignKey("DocumentDetails")]
    public Guid DocumentDetailsId { get; set; }
    public clsDocumentDetails DocumentDetails { get; set; }
    /// <summary>
    /// میزان مبلغ پرداختی
    /// </summary>
    public decimal Value { get; set; }
}
