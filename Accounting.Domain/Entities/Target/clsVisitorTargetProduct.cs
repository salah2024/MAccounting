using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Product;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Domain.Entities.Target;

[Table("tblVisitorTargetProducts")]
[Index(nameof(VisitorTargetId), nameof(ProductModelId), nameof(IsDeleted), IsUnique = true)]
public class clsVisitorTargetProduct : CustomBaseEntity
{
    #region Properties

    public Guid VisitorTargetId { get; set; }

    public Guid ProductModelId { get; set; }

    #endregion

    #region Relations

    public clsVisitorTarget VisitorTarget { get; set; }

    public clsProductModel ProductModel { get; set; }

    public ICollection<clsVisitorTargetProductDetail> TargetDetails { get; set; }

    public ICollection<clsVisitorTargetProductHistory> Histories { get; set; }
        = new List<clsVisitorTargetProductHistory>();

    #endregion
}