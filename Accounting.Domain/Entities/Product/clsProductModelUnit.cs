using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Product;

[Table("tblProductModelUnit")]
public class clsProductModelUnit : clsBaseEntity
{
    [ForeignKey("ProductModel")]
    public Guid ProductModelId { get; set; }
    public clsProductModel ProductModel { get; set; }
    [ForeignKey("BaseInfo")]
    public Guid UnitId { get; set; }
    public clsBaseInfo BaseInfo { get; set; }
    public long Count { get; set; }
    public int Level { get; set; }
    public int? LevelNumRelativeToLevel { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// آیا این واحد، واحد پیشفرض برای فروش این مدل محصول میباشد
    /// </summary>
    public bool IsDefault { get; set; }
    public ICollection<clsProductModelUnitSize> ProductModelUnitSizes { get; set; }
}