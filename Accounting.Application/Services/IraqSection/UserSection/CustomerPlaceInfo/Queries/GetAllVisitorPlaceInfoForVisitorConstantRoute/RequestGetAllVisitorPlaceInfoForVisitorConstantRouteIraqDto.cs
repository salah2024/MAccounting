using Accounting.Application.Services.DistributeSection.VisitorBasePlan.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllVisitorPlaceInfoForVisitorConstantRoute;

public class RequestGetAllVisitorPlaceInfoForVisitorConstantRouteIraqDto
{
    /// <summary>
    /// حداقل یک مسیر باید مقدار دهی شود پس این مورد الزامی است
    /// </summary>
    public HashSet<VisitorBasePlanRouteDto> VisitorPlanRoutes { get; set; }

    public RequestPagination Pagination { get; set; }
}

public class VisitorPlanRouteCustomGuildAndCategoryDto
{
    public Guid? GuildId { get; set; }

    public Guid? CategoryId { get; set; }
}