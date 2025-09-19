using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Product;

[Table("tblProductModelUnitSize")]
public class clsProductModelUnitSize:clsBaseEntity
{
    [ForeignKey("ProductModelUnit")]
    public Guid ProductModelUnitId { get; set; }
    public virtual clsProductModelUnit ProductModelUnit { get; set; }
    [Column(TypeName = "decimal(8, 2)")]
    public decimal length { get; set; }
    [Column(TypeName = "decimal(8, 2)")]
    public decimal Width { get; set; }
    [Column(TypeName = "decimal(8, 2)")]
    public decimal Height { get; set; }
    [Column(TypeName = "decimal(8, 2)")]
    public decimal Weight { get; set; }
    [Column(TypeName = "decimal(8, 2)")]
    public decimal Volume { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public bool IsActive { get; set; } = true;

}