using Accounting.Common.Attributes;

namespace Accounting.Application.Services.DistributeSection.CircularStep.Forms;

/// <summary>
/// درخواست ویرایش پله بخشنامه
/// بخشنامه ایی که نوعش برای محصول (کالا) باشد
/// و نوع فروش (مبنای فروش) تعدادی و نوع جایزه تخفیف باشد
/// </summary>
public class UpdateCircularStepWithNumbersAndDiscountFrm : UpdateCircularStepFrm
{
    /// <summary>
    /// چه تعداد یا چه مقدار اگر به فروش رسید این پله از بخشنامه اجرا گردد
    /// </summary>
    [MinValue(1)]
    public int Count { get; set; }

    /// <summary>
    /// واحد فروش
    /// این واحد باید مساوی یا بزگتر از واحد پیشفرض محصول باشد
    /// </summary>
    public Guid UnitId { get; set; }

    /// <summary>
    /// مقدار تخفیف
    /// </summary>
    public decimal DiscountValue { get; set; }

    /// <summary>
    /// نوع تخفیف
    /// درصد یا ارز جاری سیستم
    /// </summary>
    [CheckValueTypes]
    public Guid DiscountTypeId { get; set; }
}