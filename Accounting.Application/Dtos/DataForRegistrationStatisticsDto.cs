namespace Accounting.Application.Dtos;

/// <summary>
/// دیتا برای صفحه آمار ویزیتور ها
/// </summary>
public class DataForRegistrationStatisticsDto
{
    /// <summary>
    /// آمار ثبت نام روز های قبل ویزیتور ها
    /// </summary>
    public VisitorRegistrationStatistics VisitorRegistrationStatistics { get; set; }
}

public class VisitorRegistrationStatistics
{
    public List<string> PreviousDayNames { get; set; }
    public List<int> RegistrationCount { get; set; }
}