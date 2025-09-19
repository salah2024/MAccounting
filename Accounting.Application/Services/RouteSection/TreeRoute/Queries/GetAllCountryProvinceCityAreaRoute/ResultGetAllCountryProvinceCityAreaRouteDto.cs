namespace Accounting.Application.Services.RouteSection.TreeRoute.Queries.GetAllCountryProvinceCityAreaRoute;

public class ResultGetAllCountryProvinceCityAreaRouteDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public Guid? ParentId { get; set; }
    public string SectionName { get; set; }
    public bool IsNode { get; set; }
}