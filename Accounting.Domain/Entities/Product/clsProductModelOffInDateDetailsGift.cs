using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Product;

[Table("tblProductModelOffInDateDetailsGift")]
public class clsProductModelOffInDateDetailsGift : clsBaseEntity
{
    [ForeignKey("ProductModelOffInDate")]
    public Guid ProductModelOffInDateId { get; set; }
    public clsProductModelOffInDate ProductModelOffInDate { get; set; }
    /// <summary>
    /// تعداد را مشخص می نماید 
    /// مثلا به ازای 1 بسته یک عدد از کالای مشخص شده جایزه داده می شود
    /// واحدی که هدیه داده میشود  نیز مشخص میگردد
    /// مثلا به ازای یک بسته یک بسته از کالای مشخص شده هدیه داده می شود
    /// </summary>
    [Column(TypeName="decimal(18,2)")]
    public decimal Value { get; set; }
    //[ForeignKey("Unit")]
    //public Guid UnitId { get; set; }
    //public clsBaseInfo Unit { get; set; }
    public ICollection<clsProductModelOffInDateDetailsGiftValues> ProductModelOffInDateDetailsGiftValues { get; set; }
}