namespace Accounting.Application.Services.Application.Pwa.CustomerPlace.Queries.GetCustomerPlaceWithCustomerPlaceId;

public class RequestGetCustomerPlaceWithCustomerPlaceIdDto
{
    public Guid? CustomerId { get; set; }
    public Guid? CustomerPlaceInfoId { get; set; }
}