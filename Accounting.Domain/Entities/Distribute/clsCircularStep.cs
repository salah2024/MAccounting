using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Commons.Enums.Distribute;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Domain.Entities.Distribute;

/// <summary>
/// موجودیت پله های بخشنامه
/// </summary>
[Table("tblCircularSteps")]
public class clsCircularStep : clsBaseEntity
{
    #region Properties

    /// <summary>
    /// نوع فروش
    /// </summary>
    public SellType SellType { get; set; }

    /// <summary>
    /// چه تعداد یا چه مقدار اگر به فروش رسید این پله از بخشنامه اجرا گردد
    /// </summary>
    public int? Count { get; set; }

    /// <summary>
    /// واحد فروش که جایزه اعمال شود، برای مثال
    /// Count
    /// مساوی 20 است حال این 20 باید یک واحد داشته باشد برای مثال 20 کارتن
    /// </summary>
    public Guid? UnitId { get; set; }

    /// <summary>
    /// نوع جایزه
    /// </summary>
    public PrizeType PrizeType { get; set; }

    /// <summary>
    /// چه مبلغی اگر به فروش رسید این پله از بخشنامه اجرا گردد
    /// </summary>
    [Precision(14, 2)]
    public decimal? Price { get; set; }

    /// <summary>
    /// مقدار تخفیف
    /// درصد یا ارز جاری سیستم
    /// 11 %
    /// 12.50 $
    /// </summary>
    [Precision(14, 2)]
    public decimal? DiscountValue { get; set; }

    /// <summary>
    /// مقدار تخفیف درصد باشد یا ارز جاری سیستم
    /// </summary>
    public Guid? DiscountTypeId { get; set; }

    /// <summary>
    /// تعداد روز های فرجه پرداخت
    /// </summary>
    public short? PaymentDeadLineDaysCount { get; set; }

    /// <summary>
    /// این پله برای کدام بخشنامه است
    /// </summary>
    public Guid CircularId { get; set; }

    /// <summary>
    /// از چه تاریخی این پله فعال شود
    /// این تاریخ باید در بازه زمانی بخشنامه ی این پله باشد
    /// </summary>
    public DateTime FromDate { get; set; }

    /// <summary>
    /// تا چه تاریخی این پله فعال باشد
    /// این تاریخ باید در بازه زمانی بخشنامه ی این پله باشد
    /// </summary>
    public DateTime ToDate { get; set; }

    /// <summary>
    /// این پله فعال است یا خیر
    /// </summary>
    public bool IsActive { get; set; } = true;

    #endregion

    #region Relations

    public clsCircular Circular { get; set; }

    public clsBaseInfo DiscountType { get; set; }

    public clsBaseInfo Unit { get; set; }

    public ICollection<clsCircularStepPrize> Prizes { get; set; }
        = new List<clsCircularStepPrize>();

    public ICollection<clsCircularStepHistory> Histories { get; set; }
        = new List<clsCircularStepHistory>();

    #endregion
}