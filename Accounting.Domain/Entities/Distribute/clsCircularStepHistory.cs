using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Commons.Enums.Distribute;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Domain.Entities.Distribute;

/// <summary>
/// موجودیت سابقه پله های بخشنامه
/// </summary>
[Table("tblCircularStepHistories")]
public class clsCircularStepHistory : HistoryBaseEntity
{
    #region Properties

    /// <summary>
    /// این لاگ برای کدام پله است
    /// </summary>
    public Guid CircularStepId { get; set; }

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
    /// تاریخ شروع
    /// </summary>
    public DateTime FromDate { get; set; }

    /// <summary>
    /// تاریخ پایان
    /// </summary>
    public DateTime ToDate { get; set; }

    /// <summary>
    /// این پله فعال بوده است یا خیر
    /// </summary>
    public bool IsActive { get; set; }

    #endregion

    #region Relations

    public clsCircularStep CircularStep { get; set; }

    public clsBaseInfo DiscountType { get; set; }

    public clsBaseInfo Unit { get; set; }

    #endregion
}