namespace Accounting.Application.Services.RouteSection.ProvinceCity.Commands.ChangeProvinceCityPriority;

public class RequestProvinceCityChangePriorityDto
{
    public Guid ProvinceCityChangePriorityId { get; set; }
    public string UpDown { get; set; } = "Up";
}