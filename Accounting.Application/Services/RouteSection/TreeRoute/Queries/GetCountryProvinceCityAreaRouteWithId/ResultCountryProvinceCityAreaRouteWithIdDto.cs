namespace Accounting.Application.Services.RouteSection.TreeRoute.Queries.GetCountryProvinceCityAreaRouteWithId;

public class ResultCountryProvinceCityAreaRouteWithIdDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public decimal Lang { get; set; }
    public decimal Lat { get; set; }
    public Guid? ParentId { get; set; }
}