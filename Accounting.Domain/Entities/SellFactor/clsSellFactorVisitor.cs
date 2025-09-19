using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.SellFactor;

[Table("tblSellFactorVisitor")]
public class clsSellFactorVisitor:clsBaseEntity
{
    [ForeignKey("SellFactor")]
    public Guid SellFactorId { get; set; }
    public clsSellFactor SellFactor { get; set; }
    [ForeignKey("Visitor")]
    public Guid? VisitorId { get; set; }
    public clsUserInfo Visitor { get; set; }
}