using System.ComponentModel.DataAnnotations;
using Accounting.Common.Attributes;

namespace Accounting.Application.Services.DistributeSection.VisitorBasePlan.Forms;

/// <summary>
/// ساخت برنامه پایه ویزیتور
/// </summary>
public class CreateVisitorBasePlanFrm

{
    /// <summary>
    /// ویزیتور
    /// </summary>
    public Guid VisitorId { get; set; }

    /// <summary>
    /// توضیحات
    /// </summary>
    [MaxLength(1000)]
    public string? Description { get; set; }

    /// <summary>
    /// مسیر ها
    /// </summary>
    [RequiredList]
    public HashSet<VisitorBasePlanRouteDto> Routes { get; set; }
}