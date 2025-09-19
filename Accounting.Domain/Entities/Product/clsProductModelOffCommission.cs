using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Product;

[Table("tblProductModelOffCommission")]
public class clsProductModelOffCommission:clsBaseEntity
{
    [ForeignKey("ProductModel")]
    public Guid ProductModelId { get; set; }
    public virtual clsProductModel ProductModel { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    /// <summary>
    /// 1-Commission
    /// 2-Off
    /// 3-TabletShow
    /// </summary>
    [ForeignKey("BaseInfoType")]
    public Guid TypeId { get; set; }
    public virtual clsBaseInfo BaseInfoType { get; set; }
    [Column(TypeName = "decimal(8, 2)")]
    public decimal Value { get; set; }
    /// <summary>
    /// 1-Number
    /// 2-Percent %
    /// 3-Currency
    /// </summary>
    [ForeignKey("BaseInfoValueType")]
    public Guid ValueTypeId { get; set; }
    public virtual clsBaseInfo BaseInfoValueType { get; set; }
    public bool IsActive { get; set; } = true;
}