using Accounting.Common.Attributes;

namespace Accounting.Application.Services.DistributeSection.CircularStep.Forms;

/// <summary>
/// درخواست ویرایش پله بخشنامه
/// بخشنامه ایی که نوعش برای محصول (کالا) باشد
/// و نوع فروش (مبنای فروش) مبلغ و نوع جایزه تخفیف باشد
/// </summary>
public class UpdateCircularStepWithPriceAndDiscountFrm : UpdateCircularStepFrm
{
    /// <summary>
    /// چه مبلغی اگر به فروش رسید این پله از بخشنامه اجرا گردد
    /// </summary>
    [MinValue(1)]
    public decimal Price { get; set; }

    /// <summary>
    /// چه مقدار تخفیف در نظر بگیریم
    /// </summary>
    [DecimalGreaterThanZero(2)]
    public decimal DiscountValue { get; set; }

    /// <summary>
    /// نوع تخفیف درصد باشد یا مبلغ
    /// </summary>
    public Guid DiscountTypeId { get; set; }
}