namespace Accounting.Application.Services.RouteSection.ProvinceCity.Queries.GetAllCountryProvinceCityForCombo;

public class ResultAllCountryProvinceCityForComboDto
{
    public Guid ProvinceCityId { get; set; }
    public string ProvinceCityName { get; set; }
    public string Description { get; set; }
    public int Priority { get; set; }
}