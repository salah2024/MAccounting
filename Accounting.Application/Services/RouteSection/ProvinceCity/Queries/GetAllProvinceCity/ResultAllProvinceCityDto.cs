namespace Accounting.Application.Services.RouteSection.ProvinceCity.Queries.GetAllProvinceCity;

public class ResultAllProvinceCityDto
{
    public Guid ProvinceCityId { get; set; }
    public Guid? ParentId { get; set; }
    public string Name { get; set; }
    public string Des { get; set; }
    public int Priority { get; set; }
}