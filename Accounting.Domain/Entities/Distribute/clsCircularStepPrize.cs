using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Product;

namespace Accounting.Domain.Entities.Distribute;

/// <summary>
/// موجودیت کالا های جایزه ایی پله های بخشنامه
/// </summary>
[Table("tblCircularStepPrizes")]
public class clsCircularStepPrize : CustomBaseEntity
{
    #region Properties

    /// <summary>
    /// آیدی پله بخشنامه
    /// </summary>
    public Guid CircularStepId { get; set; }

    /// <summary>
    /// آیدی مدل محصول
    /// </summary>
    public Guid ProductModelId { get; set; }

    /// <summary>
    /// واحد
    /// </summary>
    public Guid UnitId { get; set; }

    /// <summary>
    /// تعداد جایزه
    /// </summary>
    public int Count { get; set; }

    /// <summary>
    /// از چه تاریخی این جایزه فعال شود
    /// این تاریخ باید در بازه زمانی پله ی این جایزه باشد
    /// </summary>
    public DateTime FromDate { get; set; }

    /// <summary>
    /// تا چه تاریخی این جایزه فعال باشد
    /// این تاریخ باید در بازه زمانی پله ی این جایزه باشد
    /// </summary>
    public DateTime ToDate { get; set; }

    /// <summary>
    /// این جایزه فعال است یا خیر
    /// </summary>
    public bool IsActive { get; set; } = true;

    #endregion

    #region Relations

    public clsBaseInfo Unit { get; set; }

    public clsProductModel ProductModel { get; set; }

    public clsCircularStep CircularStep { get; set; }

    public ICollection<clsCircularStepPrizePropertySubProperty> CircularStepPrizePropertySubProperties { get; set; }

    #endregion
}
