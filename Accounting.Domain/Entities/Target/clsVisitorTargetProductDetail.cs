using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Domain.Entities.Target;

[Table("tblVisitorTargetProductDetails")]
public class clsVisitorTargetProductDetail : CustomBaseEntity2
{
    #region Properties

    /// <summary>
    /// برای چه محصولی تارگت اضافه میشود
    /// </summary>
    public Guid VisitorTargetProductId { get; set; }

    /// <summary>
    /// واحد تارگت حجمی
    /// </summary>
    public Guid? UnitId { get; set; }

    /// <summary>
    /// تارگت حجمی
    /// </summary>
    [Precision(18, 3)]
    public decimal? VolumeTarget { get; set; }

    /// <summary>
    /// تارگت پولی
    /// واحد: ارز جاری سیستم
    /// </summary>
    [Precision(18, 3)]
    public decimal? PriceTarget { get; set; }

    #endregion

    #region Relations

    public clsVisitorTargetProduct VisitorTargetProduct { get; set; }

    public clsBaseInfo? Unit { get; set; }

    #endregion
}