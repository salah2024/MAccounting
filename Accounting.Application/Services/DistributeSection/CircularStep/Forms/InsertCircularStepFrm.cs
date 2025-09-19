using Accounting.Common.Attributes;

namespace Accounting.Application.Services.DistributeSection.CircularStep.Forms;

/// <summary>
/// درخواست ایجاد پله بخشنامه جدید
/// </summary>
public class InsertCircularStepFrm
{
    /// <summary>
    /// برای کدام بخشنامه این پله اضافه شود
    /// </summary>
    public Guid CircularId { get; set; }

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