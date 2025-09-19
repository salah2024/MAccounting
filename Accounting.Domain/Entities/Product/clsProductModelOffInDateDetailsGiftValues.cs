using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Product;

[Table("tblProductModelOffInDateDetailsGiftValues")]
public class clsProductModelOffInDateDetailsGiftValues:clsBaseEntity
{
    [ForeignKey("ProductModelOffInDateDetailsGift")]
    public Guid productModelOffInDateDetailsGiftId { get; set; }
    public clsProductModelOffInDateDetailsGift ProductModelOffInDateDetailsGift { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal Value { get; set; }
    [ForeignKey("Unit")]
    public Guid UnitId { get; set; }
    public clsBaseInfo Unit { get; set; }
    /// <summary>
    /// نوع کالا جهت جایزه را انتخاب مینماید
    /// ممکن است هیچ کالایی انتخاب نگردد
    /// </summary>
    [ForeignKey("ProductModel")]
    public Guid ProductModelId { get; set; }
    public clsProductModel ProductModel { get; set; }
}