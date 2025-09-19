namespace Accounting.Application.Services.RouteSection.Area.Queries.GetAllAreaForCombo;

public class ResultGetAllAreaForComboDto
{
    public Guid AreaId { get; set; }
    public string AreaName { get; set; }
    public Guid? CityId { get; set; }
}