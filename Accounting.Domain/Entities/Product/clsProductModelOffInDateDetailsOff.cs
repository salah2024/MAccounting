using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Product;

[Table("tblProductModelOffInDateDetailsOff")]
public class clsProductModelOffInDateDetailsOff:clsBaseEntity
{
    [ForeignKey("ProductModelOffInDate")]
    public Guid ProductModelOffInDateId { get; set; }
    public clsProductModelOffInDate ProductModelOffInDate { get; set; }
    /// <summary>
    /// تعداد را برای تخفیف مشخص می نماید
    /// مثلا به  ازای 1 بسته 1 درصد تخفیف 
    /// به ازای 2 بسته 2 درصد تخفیف
    /// </summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal Value { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal OffValue { get; set; }
    /// <summary>
    /// نوع تخفیف را مشخص مینماید
    /// مثلا درصد یا ارز میباشد
    /// </summary>
    [ForeignKey("OffType")]
    public Guid? OffTypeId { get; set; }
    public clsBaseInfo? OffType { get; set; }
}