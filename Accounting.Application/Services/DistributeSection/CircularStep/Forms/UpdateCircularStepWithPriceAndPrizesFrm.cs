using Accounting.Common.Attributes;

namespace Accounting.Application.Services.DistributeSection.CircularStep.Forms;

/// <summary>
/// درخواست ویرایش پله بخشنامه
/// بخشنامه ایی که نوعش برای محصول (کالا) باشد
/// و نوع فروش (مبنای فروش) مبلغ و نوع جایزه محصول (کالا) باشد
/// </summary>
public class UpdateCircularStepWithPriceAndPrizesFrm : UpdateCircularStepFrm
{
    /// <summary>
    /// چه مبلغی اگر به فروش رسید این پله از بخشنامه اجرا گردد
    /// </summary>
    [MinValue(1)]
    public decimal Price { get; set; }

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