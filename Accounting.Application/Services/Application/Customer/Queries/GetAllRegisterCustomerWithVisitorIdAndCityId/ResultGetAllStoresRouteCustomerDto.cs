namespace Accounting.Application.Services.Application.Customer.Queries.GetAllRegisterCustomerWithVisitorIdAndCityId;

public class ResultGetAllStoresRouteCustomerDto
{
    public Guid CityId { get; set; }
    public Guid AreaId { get; set; }
    public Guid RouteId { get; set; }

    public string CityTitle { get; set; }
    public string AreaTitle { get; set; }
    public string RouteTitle { get; set; }

}