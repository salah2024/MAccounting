using Accounting.Common.Attributes;

namespace Accounting.Application.Services.DistributeSection.CircularStep.Forms;

/// <summary>
/// درخواست ویرایش پله بخشنامه
/// بخشنامه ایی که نوعش برای محصول (کالا) باشد
/// و نوع فروش (مبنای فروش) تعدادی و نوع جایزه محصول (کالا) باشد
/// </summary>
public class UpdateCircularStepWithNumbersAndPrizesFrm : UpdateCircularStepFrm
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

    private HashSet<CircularStepPrizeForUpdateDto> _prizes = new(new CircularStepPrizeForUpdateDtoComparer());

    /// <summary>
    /// محصولات جایزه این پله
    /// </summary>
    [RequiredList]
    public List<CircularStepPrizeForUpdateDto> Prizes
    {
        get => _prizes.ToList();
        set => _prizes = new HashSet<CircularStepPrizeForUpdateDto>(value, new CircularStepPrizeForUpdateDtoComparer());
    }
}