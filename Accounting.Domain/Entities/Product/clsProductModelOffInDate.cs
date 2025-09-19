using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Product;

[Table("tblProductModelOffInDate")]
public class clsProductModelOffInDate:clsBaseEntity
{
    [ForeignKey("ProductModel")]
    public Guid ProductModelId { get; set; }
    public clsProductModel ProductModel { get; set; }
    [ForeignKey("Unit")]
    public Guid UnitId { get; set; }
    public clsBaseInfo Unit { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    /// <summary>
    /// 1-Store
    /// 2-InnerSystem
    /// 3-AllSys
    /// </summary>
    [ForeignKey("UseFor")]
    public Guid UseForId { get; set; }
    public clsBaseInfo UseFor { get; set; }
    public ICollection<clsProductModelOffInDateDetailsOff> ProductModelOffInDateDetailsOffs { get; set; }
    public ICollection<clsProductModelOffInDateDetailsGift> ProductModelOffInDateDetailsGifts { get; set; }
}