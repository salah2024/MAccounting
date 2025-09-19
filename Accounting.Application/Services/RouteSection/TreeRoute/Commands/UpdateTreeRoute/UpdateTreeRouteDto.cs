namespace Accounting.Application.Services.RouteSection.TreeRoute.Commands.UpdateTreeRoute;

public class UpdateTreeRouteDto
{
    public Guid Id { get; set; }
    public string SectionName { get; set; }
    public string Name { get; set; }
    public decimal Lang { get; set; }
    public decimal Lat { get; set; }
}