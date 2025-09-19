namespace Accounting.Application.Services.Application.Pwa.CustomerPlace.Queries.GetCustomerPlaceRacoWithCustomerPlaceId;

public class RequestGetCustomerPlaceRacoWithCustomerPlaceIdDto
{
    public Guid? CustomerId { get; set; }
    public Guid? CustomerPlaceInfoId { get; set; }
    public Guid LanguageId { get; set; }
}