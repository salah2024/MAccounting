namespace Accounting.Application.Services.RouteSection.TreeRoute.Commands.InsertNewTreeRoute;

public class InsertNewTreeRouteDto
{
    public string SectionName { get; set; }
    public string Name { get; set; }
    public decimal Lang { get; set; }
    public decimal Lat { get; set; }
    public Guid? ParentId { get; set; }
}