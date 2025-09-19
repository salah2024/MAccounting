namespace Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllLocationsPlaceOfCustomer;

public class RequestGetAllLocationsPlaceOfCustomerDto
{
    public Guid CustomerId { get; set; }
    public Guid CityId { get; set; }
}