using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.DistributeSection.VisitorDailyPlan.Forms;

/// <summary>
/// درخواست ایجاد برنامه روزانه ویزیتور
/// </summary>
public class CreateVisitorDailyPlanFrm
{
    /// <summary>
    /// این برنامه برای کدام ویزیتور است
    /// </summary>
    public Guid VisitorId { get; set; }

    /// <summary>
    /// روز ویزیت
    /// </summary>
    public DateTime VisitDate { get; set; }

    /// <summary>
    /// شرح
    /// </summary>
    [MaxLength(1000)]
    public string? Description { get; set; }

    /// <summary>
    /// تعداد ویزیت خارج از برنامه
    /// </summary>
    public int? UnplanVisitCount { get; set; }

    /// <summary>
    /// مغازه هایی که استثناء هستند
    /// </summary>
    public HashSet<Guid>? ExcludeCustomerPlaceInfo { get; set; }

    /// <summary>
    /// مسیر های این برنامه روزانه
    /// </summary>
    public HashSet<VisitorDailyPlanRouteDto> VisitorDailyPlanRoutes { get; set; }
        = new(new VisitorDailyPlanRouteDtoComparer());
}

public class VisitorDailyPlanRouteDto
{
    /// <summary>
    /// آیدی کشور یا استان یا شهرستان یا منطقه یا مسیر
    /// </summary>
    public Guid RouteId { get; set; }

    /// <summary>
    /// در این مسیر فقط بتواند این دسته بندی ها و صنف ها را بفروشد
    /// </summary>
    public List<VisitorDailyPlanRouteCustomGuildAndCategoryDto>? CustomGuildAndCategories { get; set; }
}

public class VisitorDailyPlanRouteDtoComparer : IEqualityComparer<VisitorDailyPlanRouteDto>
{
    public bool Equals(VisitorDailyPlanRouteDto? x, VisitorDailyPlanRouteDto? y)
    {
        if (ReferenceEquals(x, y)) return true;
        if (ReferenceEquals(x, null)) return false;
        if (ReferenceEquals(y, null)) return false;
        if (x.GetType() != y.GetType()) return false;
        return x.RouteId.Equals(y.RouteId);
    }

    public int GetHashCode(VisitorDailyPlanRouteDto obj)
    {
        return obj.RouteId.GetHashCode();
    }
}

public class VisitorDailyPlanRouteCustomGuildAndCategoryDto
{
    public Guid? GuildId { get; set; }

    public Guid? CategoryId { get; set; }
}