using Accounting.Domain.Entities.Commons.Enums.Distribute;

namespace Accounting.Application.Services.DistributeSection.CircularStep.Forms;

/// <summary>
/// کلاس اصلی ویرایش پله بخشنامه
/// </summary>
public class MainUpdateCircularStepDto : UpdateCircularStepFrm
{
    /// <summary>
    /// چه تعداد یا چه مقدار اگر به فروش رسید این پله از بخشنامه اجرا گردد
    /// </summary>
    public int Count { get; set; }

    /// <summary>
    /// واحد فروش
    /// این واحد باید مساوی یا بزگتر از واحد پیشفرض محصول باشد
    /// </summary>
    public Guid? UnitId { get; set; }

    /// <summary>
    /// جایزه: تخفیف
    /// مقدار تخفیف
    /// </summary>
    public decimal? DiscountValue { get; set; }

    /// <summary>
    /// جایزه: تخفیف
    /// نوع تخفیف
    /// درصد یا ارز جاری سیستم
    /// </summary>
    public Guid? DiscountTypeId { get; set; }

    /// <summary>
    /// تعداد روز های فرجه پرداخت
    /// </summary>
    public short? PaymentDeadLineDaysCount { get; set; }

    /// <summary>
    /// مبنای فروش: مبلغ
    /// اگر این مبلغ در فاکتور فروش به فروش رسید
    /// </summary>
    public int? Price { get; set; }

    /// <summary>
    /// محصولات جایزه این پله
    /// </summary>
    public List<CircularStepPrizeForUpdateDto> Prizes { get; set; }

    /// <summary>
    /// نوع فروش یا مبنای فروش
    /// </summary>
    public SellType SellType { get; set; }

    /// <summary>
    /// نوع جایزه
    /// </summary>
    public PrizeType PrizeType { get; set; }
}