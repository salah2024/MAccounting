using Accounting.Common.Attributes;

namespace Accounting.Application.Services.Application.Users.Queries.GetAllVisitorRegistrationStatistics;

/// <summary>
/// درخواست برای آمار ثبت نام کل ویزیتور ها
/// </summary>
public class RequestGetAllVisitorRegistrationStatisticsDto
{
    /// <summary>
    /// تاریخ شروع
    /// </summary>
    public DateOnly? StartDate { get; set; }

    /// <summary>
    /// تاریخ پایان
    /// </summary>
    [GreaterThan(nameof(StartDate), timeMaxValue: true)]
    public DateOnly? EndDate { get; set; }
}