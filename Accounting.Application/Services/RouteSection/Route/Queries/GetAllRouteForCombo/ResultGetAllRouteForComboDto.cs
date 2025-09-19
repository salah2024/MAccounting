namespace Accounting.Application.Services.RouteSection.Route.Queries.GetAllRouteForCombo;

public class ResultGetAllRouteForComboDto
{
    public Guid RouteId { get; set; }
    public string RouteName { get; set; }
    public Guid? AreaId { get; set; }
}