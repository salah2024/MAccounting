namespace Accounting.Application.Services.Application.Pwa.CustomerPlace.Queries.GetCustomerPlaceWithCustomerPlaceId;

public class ResultGetCustomerPlaceWithCustomerPlaceIdDto
{
    public Guid CustomerPlaceInfoId { get; set; }
    public Guid CustomerId { get; set; }
    public decimal Lat { get; set; }
    public decimal Lng { get; set; }
    public string Name { get; set; }
    public string PostalCode { get; set; }
    public string Address { get; set; }
    public string Phone { get; set; }
    public decimal Metrazh { get; set; }
    public Guid GuildId { get; set; }
    public Guid ClassId { get; set; }
    public bool IsHasLicense { get; set; }
    public bool IsWholeSeller { get; set; }
    public bool OwnerShipType { get; set; }
    public string? RegisterCode { get; set; }
    public string? NationalCode { get; set; }
    public string? EconomicCode { get; set; }
    public Guid? CountryId { get; set; }
    public Guid? ProvinceId { get; set; }
    public Guid? CityId { get; set; }
    public Guid? AreaId { get; set; }
    public Guid RouteId { get; set; }
    public bool IsLegalCustomer => !string.IsNullOrEmpty(RegisterCode)
                                   && !string.IsNullOrEmpty(NationalCode)
                                   && !string.IsNullOrEmpty(EconomicCode);

    public bool IsConfirm { get; set; }
}