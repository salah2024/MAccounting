using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Queries.GetAllVisitorPlaceInfoForVisitorConstantRoute;

namespace Accounting.Application.Services.DistributeSection.VisitorBasePlan.Forms;

/// <summary>
/// مسیر برنامه پایه ویزیتور
/// </summary>
public class VisitorBasePlanRouteDto
{
    /// <summary>
    /// آیدی کشور یا استان یا شهرستان یا منطقه یا مسیر
    /// </summary>
    public Guid RouteId { get; set; }

    /// <summary>
    /// فقط این دسته بندی و صنف ها را بفروشد
    /// </summary>
    public List<VisitorPlanRouteCustomGuildAndCategoryDto>? CustomGuildAndCategories { get; set; }

    public override bool Equals(object? obj)
    {
        if (obj is VisitorBasePlanRouteDto visitorBasePlanRoute)
        {
            return visitorBasePlanRoute.RouteId == RouteId;
        }

        return false;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(RouteId);
    }
}