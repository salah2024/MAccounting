namespace Accounting.Application.Services.DistributeSection.VisitorDailyPlan.Queries;

/// <summary>
/// دیتا برای صفحه ایجاد برنامه روزانه ویزیتور
/// </summary>
public class GetDataForCreateVisitorDailyPlanDto
{
    /// <summary>
    /// شماره ماه جاری
    /// </summary>
    public byte CurrentMonthNumber { get; set; } 

    /// <summary>
    /// روز شروع ماه
    /// از شنبه 0 تا جمعه 7
    /// </summary>
    public byte StartDayOfMonth { get; set; }

    /// <summary>
    /// تعداد روز ماه
    /// 31-30-29
    /// </summary>
    public byte MonthDaysCount { get; set; }



}