namespace Accounting.Application.Services.DistributeSection.CircularStep.Forms;

public enum CircularStepType
{
    /// <summary>
    /// نوع بخشنامه محصول
    /// مبنای فروش (نوع فروش) تعدادی
    /// نوع جایزه کالا
    /// </summary>
    ProductAndNumbersAndPrizes,

    /// <summary>
    /// نوع بخشنامه محصول
    /// مبنای فروش (نوع فروش) تعدادی
    /// نوع جایزه تخفیف
    /// </summary>
    ProductAndNumbersAndDiscount,

    /// <summary>
    /// نوع بخشنامه محصول
    /// مبنای فروش (نوع فروش) تعدادی
    /// نوع جایزه فرجه پرداخت
    /// </summary>
    ProductAndNumbersAndPaymentDeadLineDaysCount,

    /// <summary>
    /// نوع بخشنامه محصول
    /// مبنای فروش (نوع فروش) مبلغ
    /// نوع جایزه کالا
    /// </summary>
    ProductAndPriceAndPrizes
}