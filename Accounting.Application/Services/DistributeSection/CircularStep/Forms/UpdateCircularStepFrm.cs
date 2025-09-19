using Accounting.Common.Attributes;

namespace Accounting.Application.Services.DistributeSection.CircularStep.Forms;

/// <summary>
/// درخواست ویرایش پله بخشنامه
/// </summary>
public class UpdateCircularStepFrm
{
    /// <summary>
    /// این پله فعال باشد یا خیر ؟
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// آیدی بخشنامه
    /// </summary>
    public Guid CircularStepId { get; set; }

    /// <summary>
    /// این پله از چه تاریخی فعال شود
    /// </summary>
    public DateTime FromDate { get; set; }

    /// <summary>
    /// این پله تا چه تاریخی فعال باشد
    /// </summary>
    [GreaterThan(nameof(FromDate))]
    public DateTime ToDate { get; set; }
}