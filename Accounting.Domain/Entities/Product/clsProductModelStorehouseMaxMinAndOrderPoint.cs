using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Product;

[Table("tblProductModelStorehouseMaxMinAndOrderPoint")]
public class clsProductModelStorehouseMaxMinAndOrderPoint : clsBaseEntity
{
    public decimal? MinValue { get; set; }
    public decimal? MaxValue { get; set; }
    public decimal? OrderPointValue { get; set; }
    [ForeignKey("Unit")]
    public Guid UnitId { get; set; }
    public clsBaseInfo Unit { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public bool IsActive { get; set; }
    [ForeignKey("ProductModelStorehouse")]
    public Guid ProductModelStorehouseId { get; set; }
    public virtual clsProductModelStorehouse ProductModelStorehouse {get;set;}
}