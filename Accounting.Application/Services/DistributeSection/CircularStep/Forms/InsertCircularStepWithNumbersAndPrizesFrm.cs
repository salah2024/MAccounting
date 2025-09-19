using Accounting.Common.Attributes;

namespace Accounting.Application.Services.DistributeSection.CircularStep.Forms;

/// <summary>
/// درخواست ایجاد پله بخشنامه
/// بخشنامه ایی که نوعش برای محصول (کالا) باشد
/// و نوع فروش (مبنای فروش) تعدادی و نوع جایزه محصول (کالا) باشد
/// </summary>
public class InsertCircularStepWithNumbersAndPrizesFrm : InsertCircularStepFrm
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

    private HashSet<CircularStepPrizeForAddDto> _prizes = new(new CircularStepPrizeForAddDtoComparer());

    /// <summary>
    /// محصولات جایزه این پله
    /// </summary>
    [RequiredList]
    public List<CircularStepPrizeForAddDto> Prizes
    {
        get => _prizes.ToList();
        set => _prizes = new HashSet<CircularStepPrizeForAddDto>(value, new CircularStepPrizeForAddDtoComparer());
    }
}