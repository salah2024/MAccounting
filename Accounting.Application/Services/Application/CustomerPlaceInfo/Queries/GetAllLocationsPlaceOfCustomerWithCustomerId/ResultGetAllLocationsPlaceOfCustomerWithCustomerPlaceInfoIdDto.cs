namespace Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllLocationsPlaceOfCustomerWithCustomerId;

public class ResultGetAllLocationsPlaceOfCustomerWithCustomerPlaceInfoIdDto
{
    public Guid CustomerPlaceInfoId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid? CreatorId { get; set; }
    public Guid CityId { get; set; }
    public string? CityTitle { get; set; }
    public Guid AreaId { get; set; }
    public Guid RouteId { get; set; }
    public string Name { get; set; }
    public string Address { get; set; }
    public string PostalCode { get; set; }
    public decimal Lng { get; set; }
    public decimal Lat { get; set; }
    public Guid? GuildId { get; set; }
    public Guid? ClassId { get; set; }
    public bool? IsLegalCustomer { get; set; }
    public string? RegisterCode { get; set; }
    public string? NationalCode { get; set; }
    public string? EconomicCode { get; set; }
    public string Phone { get; set; }
    public bool IsHasLicense { get; set; }
    public Guid IsOwnerShipId { get; set; }
    public bool IsHoleSeller { get; set; }
    public decimal Metrazh { get; set; }
    public string[]? Keywords { get; set; }
    public int? personnelCount { get; set; }
    public bool? IsAnyPhoto { get; set; }
    public bool? IsAnyVideo { get; set; }
    public string[]? lstAllSocialMediaTypeIds { get; set; }
    public double? MaxOrderSize { get; set; }
    public bool? IsConfirmed { get; set; }
    public bool? IsDeleted { get; set; }
    public string? AreaTitle { get; set; }
    public string? RouteTitle { get; set; }
    public string? GuildTitle { get; set; }
    public string? ClassTitle { get; set; }
    public string? OwnerShipTitle { get; set; }
    public string? InsertDate { get; set; }
    public string? UpdateTime { get; set; }
    public string? ConfirmedTime { get; set; }
}