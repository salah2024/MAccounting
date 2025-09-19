using Accounting.Common.Dto;

namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetConfirmedFactorsForOutgoingRemittance;

/// <summary>
/// درخواست برای صفحه حواله خروج
/// </summary>
public class RequestOutgoingRemittanceDto
{
    /// <summary>
    /// مقادیر صفحه بندی
    /// </summary>
    public RequestPagination Pagination { get; set; } = new();

    /// <summary>
    /// آیدی های ویزیتور ها
    /// </summary>
    public List<Guid>? VisitorIds { get; set; }

    /// <summary>
    /// تاریخ شروع
    /// </summary>
    public DateOnly? BeginDate { get; set; }

    /// <summary>
    /// تاریخ پایان
    /// </summary>
    public DateOnly? EndDate { get; set; }

    /// <summary>
    /// آیدی مسیر یا منطقه یا شهر یا استان یا کشور
    /// جستجو در چه مسیری انجام شود
    /// </summary>
    public Guid? RouteId { get; set; }
}