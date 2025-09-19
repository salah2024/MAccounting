using Accounting.Common.Attributes;

namespace Accounting.Application.Services.DistributeSection.CircularStep.Forms;

/// <summary>
/// درخواست ویرایش پله بخشنامه
/// بخشنامه ایی که نوعش برای محصول (کالا) باشد
/// و نوع فروش (مبنای فروش) مبلغ و نوع جایزه فرجه پرداخت باشد
/// </summary>
public class UpdateCircularStepWithPriceAndPaymentDeadLineDaysCountFrm : UpdateCircularStepFrm
{
    /// <summary>
    /// چه مبلغی اگر به فروش رسید این پله از بخشنامه اجرا گردد
    /// </summary>
    [MinValue(1)]
    public decimal Price { get; set; }

    /// <summary>
    /// تعداد روز های فرجه پرداخت
    /// </summary>
    [MinValue(1)]
    public short PaymentDeadLineDaysCount { get; set; }
}