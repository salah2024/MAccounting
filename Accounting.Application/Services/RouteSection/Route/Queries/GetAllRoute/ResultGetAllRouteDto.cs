namespace Accounting.Application.Services.RouteSection.Route.GetAllRoute.Queries;

public class ResultGetAllRouteDto
{
    public Guid RouteId { get; set; }
    public string RouteName { get; set; }
    public decimal Lang { get; set; }
    public decimal Lat { get; set; }
    public Guid? AreaId { get; set; }
}